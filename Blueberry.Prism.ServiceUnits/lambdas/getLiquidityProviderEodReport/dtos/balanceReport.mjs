export class BalanceReport {
	constructor(data) {
		this.openingBalance = parseFloat(data["Opening Balance"] || 0);
		this.netMovement = parseFloat(data["Net Movement"] || 0);
		this.closingBalance = parseFloat(data["Closing Balance"] || 0);
		this.closingUsdValue = parseFloat(data["Closing USD Value"] || 0);
	}

	static fromCsvRecord(record) {
		return new BalanceReport(record);
	}
}
