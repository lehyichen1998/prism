export class ReportingAdapter {
	constructor(baseUrl, secrets) {
		this.baseUrl = baseUrl;
		this.secrets = secrets;
		this.downloadPath = "/tmp/downloads";
	}

	async getEodReport(page, fromDate, toDate) {
		throw new Error("Method not implemented");
	}
}
