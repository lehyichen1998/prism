import { BalanceReport } from "../dtos/balanceReport.mjs";
import { EodReport } from "../dtos/eodReport.mjs";
import { MarginReport } from "../dtos/marginReport.mjs";
import { readCsv } from "../utils/csv-helper.mjs";
import { downloadFile, login } from "../utils/webscraper-helpers.mjs";
import { ReportingAdapter } from "./adapters.mjs";

export class ISamReportingAdapter extends ReportingAdapter {
	constructor(secrets) {
		super("https://terminus.isam-securities.com", secrets);
	}

	async getEodReport(page, fromDate, toDate) {
		await page.goto(this.baseUrl);

		await login(
			page,
			this.baseUrl,
			{
				username: this.secrets.IsamWebUsername,
				usernameIdentifier: "#username",
			},
			{
				password: this.secrets.IsamWebPassword,
				passwordIdentifier: "input[name='password']",
			},
			"button[name='loginSubmit']"
		);

		let eod = await this.getFromBalanceReport(page, fromDate, toDate);
		eod = await this.updateEodWithCashMovementsReport(
			page,
			fromDate,
			toDate,
			eod
		);
		eod = await this.updateEodWithMarginReport(page, fromDate, eod);

		return eod;
	}

	async getFromBalanceReport(page, fromDate, toDate) {
		let eod = null;
		await page.goto(`${this.baseUrl}/cashbalance`);
		await this.setDateRange(page, fromDate, toDate, "text/Opening Balance");

		const file = await downloadFile(
			page,
			"img#balance1Download",
			this.downloadPath,
			"BLB001"
		);

		if (file == null) {
			return eod;
		}

		const records = await readCsv(file);
		if (records && records.length > 0) {
			const balance = BalanceReport.fromCsvRecord(records[0]);
			if (balance != null) {
				return EodReport.fromBalanceReport(eod, balance);
			}
		}

		return eod;
	}

	async updateEodWithCashMovementsReport(page, fromDate, toDate, eod) {
		await this.setDateRange(page, fromDate, toDate, "text/Cash Movements");

		const file = await downloadFile(
			page,
			"img#movementsDownload",
			this.downloadPath,
			"Cash_Movements"
		);

		if (file == null) {
			return eod;
		}

		const records = await readCsv(file);
		if (records && records.length > 0) {
			eod = EodReport.fromCashMovementsReport(eod, records);
		}

		return eod;
	}

	async updateEodWithMarginReport(page, fromDate, eod) {
		await page.goto(`${this.baseUrl}/margin`);
		await this.setDateField(page, fromDate, "eodDate", true);

		await page.waitForSelector("button#marginSubmit", { visible: true });

		await page.evaluate(() => {
			document.querySelector("button#marginSubmit").click();
		});

		await page.waitForSelector(`text/Margin Utilisation for ${fromDate}`);

		const file = await downloadFile(
			page,
			"img#marginUtilisationDownload",
			this.downloadPath,
			"Margin_Utilisation"
		);

		if (file == null) {
			return eod;
		}

		const records = await readCsv(file);
		if (records && records.length > 0) {
			const marginReport = MarginReport.fromCsvRecord(records[0]);
			eod = EodReport.fromMarginReport(eod, marginReport);
		}

		return eod;
	}

	async setDateRange(page, fromDate, toDate, nextSelector) {
		if (nextSelector === "text/Cash Movements") {
			await page.evaluate(() => {
				$("#displayType").select2("val", "Movements").trigger("change");
			});
		}

		await this.setDateField(page, fromDate, "eodFromDate");
		await this.setDateField(page, toDate, "eodToDate", true);

		await page.waitForSelector("button#cashSubmit", { visible: true });

		await page.evaluate(() => {
			document.querySelector("button#cashSubmit").click();
		});

		await page.waitForSelector(nextSelector);
	}

	async setDateField(page, date, dateIdentifier, manualInput = false) {
		await page.waitForSelector(`input#${dateIdentifier}.datepicker`);
		await page.click(`.picker__input#${dateIdentifier}`);

		const unixTimestamp = new Date(date).setHours(0, 0, 0, 0);
		const selector = `.picker__day[data-pick='${unixTimestamp}']`;

		await page.waitForSelector(selector);
		await page.click(selector);

		if (manualInput) {
			await page.evaluate(
				(dateId, dateStr) => {
					document.querySelector(`input[name="${dateId}"]`).value = dateStr;
				},
				dateIdentifier,
				date
			);
		}
	}
}
