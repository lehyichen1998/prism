export class CashMovementReport {
	constructor(data) {
		this.type = data["Type"] || "";
		this.quantity = parseFloat(data["Quantity"] || 0);
	}

	static fromCsvRecord(record) {
		return new CashMovementReport(record);
	}
}
