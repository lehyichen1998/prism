import { AccountSummaryReport } from "../dtos/accountSummaryReport.mjs";
import { EodReport } from "../dtos/eodReport.mjs";
import { readCsv } from "../utils/csv-helper.mjs";
import { downloadFile, login } from "../utils/webscraper-helpers.mjs";
import { ReportingAdapter } from "./adapters.mjs";

export class LmaxReportingAdapter extends ReportingAdapter {
	constructor(secrets) {
		super("https://account.lmaxtrader.com", secrets);
	}

	async getEodReport(page, fromDate, toDate) {
		await page.goto(this.baseUrl);

		await login(
			page,
			this.baseUrl,
			{
				username: this.secrets.LmaxUsername,
				usernameIdentifier: "#username",
			},
			{
				password: this.secrets.LmaxPassword,
				passwordIdentifier: "#password",
			},
			"#login-button"
		);

		await this.setDateRange(page, fromDate, toDate);
		const file = await downloadFile(
			page,
			"#account-summary-download button.download",
			this.downloadPath,
			"account-summary"
		);

		if (file == null) {
			return null;
		}

		const records = await readCsv(file);
		if (records && records.length > 0) {
			const summary = AccountSummaryReport.fromCsvRecord(records[0]);
			return EodReport.fromAccountSummaryReport(null, summary);
		}

		return null;
	}

	async setDateRange(page, fromDate, toDate) {
		await page.evaluate(
			({ fromDate, toDate }) => {
				const summaryForm = document.querySelector("#account-summary-download");
				summaryForm.querySelector('input[name="fromDate"]').value = fromDate;
				summaryForm.querySelector('input[name="toDate"]').value = toDate;
			},
			{ fromDate, toDate }
		);
	}
}
