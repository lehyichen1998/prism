export class AccountSummaryReport {
	constructor(data) {
		this.openingBalance = parseFloat(data["Opening Balance"] || 0);
		this.openingProfitAndLoss = parseFloat(data["Opening Profit & Loss"] || 0);
		this.netDeposits = parseFloat(data["Net Deposits"] || 0);
		this.adjustments = parseFloat(data["Adjustments"] || 0);
		this.interAccountTransfers = parseFloat(
			data["Inter Account Transfers"] || 0
		);
		this.realisedProfitAndLoss = parseFloat(
			data["Realised Profit & Loss"] || 0
		);
		this.commission = parseFloat(data["Commission"] || 0);
		this.dividends = parseFloat(data["Dividends"] || 0);
		this.financing = parseFloat(data["Financing"] || 0);
		this.closingBalance = parseFloat(data["Closing Balance"] || 0);
		this.closingProfitAndLoss = parseFloat(data["Closing Profit & Loss"] || 0);
		this.closingEquity = parseFloat(data["Closing Equity"] || 0);
		this.marginOnOpenPositions = parseFloat(
			data["Margin on Open Positions"] || 0
		);
		this.availableToTrade = parseFloat(data["Available to Trade"] || 0);
		this.marketDataFees = parseFloat(data["Market Data Fees"] || 0);
		this.apiFees = parseFloat(data["API Fees"] || 0);
	}

	static fromCsvRecord(record) {
		return new AccountSummaryReport(record);
	}
}
