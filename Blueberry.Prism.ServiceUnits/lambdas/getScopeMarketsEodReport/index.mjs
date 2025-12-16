import { DeleteObjectCommand, GetObjectCommand, S3Client } from "@aws-sdk/client-s3";
import * as cheerio from "cheerio";
import { simpleParser } from "mailparser";
import { DailyConfirmationReport } from "./dtos/dailyConfirmationReport.mjs";
import { EodReport } from "./dtos/eodReport.mjs";
import { getSecrets } from "./services/secretsManagerService.mjs";

const WEBHOOK_URL = "https://webhooks.blueberrytechnologies.io/8nntj4s44dvw62";

export async function handler(event) {
	const bucket = event.Records[0].s3.bucket.name;
	const key = decodeURIComponent(
		event.Records[0].s3.object.key.replace(/\+/g, " ")
	);

	const s3Client = new S3Client();
	const command = new GetObjectCommand({
		Bucket: bucket,
		Key: key,
	});

	const response = await s3Client.send(command);
	const email = await simpleParser(response.Body);

	const deleteParams = new DeleteObjectCommand({
		Bucket: bucket,
		Key: key,
	});

	await s3Client.send(deleteParams);

	if (email.html) {
		const $ = cheerio.load(email.html);

		let dateValue = null;

		$("tr").each((i, row) => {
			if (!!dateValue) return;

			const rowText = $(row).text();

			if (rowText.includes("A/C No") && rowText.includes("Currency")) {
				$(row)
					.find("b")
					.each((j, boldTag) => {
						const text = $(boldTag).text().trim();

						if (/^\d{4}\.\d{2}\.\d{2} \d{2}:\d{2}$/.test(text)) {
							dateValue = text.replace(/\./g, "-").split(" ")[0];
						}
					});
			}
		});

		const confirmationReport = DailyConfirmationReport.fromEmailHtml($);
		const eodReport = EodReport.fromDailyConfirmationReport(confirmationReport);
		eodReport.date = dateValue;
		const secrets = await getSecrets();

		const headers = {
			"X-Api-Key": secrets.ScopeMarketsWebhookApiKey,
			"Content-Type": "application/json",
		};

		const response = await fetch(WEBHOOK_URL, {
			method: "POST",
			headers,
			body: JSON.stringify(eodReport),
		});

		if (response.ok) {
			return {
				statusCode: 200,
				body: JSON.stringify(eodReport),
			};
		} else {
			return {
				statusCode: 500,
				body: JSON.stringify({ error: "Failed to send EOD report" }),
			};
		}
	}
}
