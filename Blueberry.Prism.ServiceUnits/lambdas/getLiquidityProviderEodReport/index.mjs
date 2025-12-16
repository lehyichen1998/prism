import chromium from "@sparticuz/chromium";
import puppeteer from "puppeteer";
import { getAdapter } from "./services/adapterResolvers.mjs";

export async function handler(event) {
	let provider = event.provider;
	let fromDate = event.fromDate;
	let toDate = event.toDate;
	let browser;
	try {
		const parsedBody = JSON.parse(event.body || "{}");
		provider = provider ?? parsedBody.provider;
		fromDate = fromDate ?? parsedBody.fromDate;
		toDate = toDate ?? parsedBody.toDate;
		const launchOptions = {
			args: [...chromium.args, "--no-sandbox", "--disable-setuid-sandbox"],
			executablePath: await chromium.executablePath(),
			headless: true,
		};

		browser = await puppeteer.launch(launchOptions);
		console.log("Launching browser success");
		let page = await browser.newPage();

		const adapter = await getAdapter(provider);
		const eodReport = await adapter.getEodReport(page, fromDate, toDate);

		if (eodReport) {
			return {
				statusCode: 200,
				body: JSON.stringify(eodReport),
			};
		}

		return {
			statusCode: 204,
		};
	} catch (err) {
		console.error("Puppeteer error:", err);

		return {
			statusCode: 500,
			body: JSON.stringify({
				error: true,
				message: err.message || "Unknown error",
				stack: err.stack || null,
			}),
		};
	} finally {
		if (browser) await browser.close();
	}
}
