export class MarginReport {
	constructor(data) {
		this.collateralLevel = parseFloat(data["Collateral Level"] || 0);
		this.unrealisedPnL = parseFloat(data["Unrealised PnL"] || 0);
		this.marginCredit = parseFloat(data["Margin Credit"] || 0);
		this.marginEquity = parseFloat(data["Margin Equity"] || 0);
		this.marginRequirement = parseFloat(data["Margin Requirement"] || 0);
		this.preDeliveredCollateral = parseFloat(
			data["Pre Delivered Collateral"] || 0
		);
		this.marginUtilisation = parseFloat(data["Margin Utilisation"] || 0);
	}

	static fromCsvRecord(record) {
		return new MarginReport(record);
	}
}
