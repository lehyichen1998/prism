export class EodReport {
	constructor() {
		this.date = null;
		this.equity = 0;
		this.balance = 0;
		this.equityDayChange = 0;
		this.balanceDayChange = 0;
		this.tradePL = 0;
		this.dividends = 0;
		this.rollover = 0;
		this.financing = 0;
		this.commission = 0;
		this.adhocFees1 = 0;
		this.adhocFees2 = 0;
		this.netPL = 0;
		this.marginUsed = 0;
		this.margin = 0;
	}

	static fromDailyConfirmationReport(confirmationReport) {
		const eod = new EodReport();

		eod.equity = confirmationReport.equity;
		eod.balance = confirmationReport.balance;
		eod.equityDayChange =
			confirmationReport.equity -
			confirmationReport.previousLedgerBalance -
			confirmationReport.floatingPnl;
		eod.balanceDayChange =
			confirmationReport.balance - confirmationReport.previousLedgerBalance;
		eod.tradePL = confirmationReport.closedTradePnl;
		eod.marginUsed = confirmationReport.marginRequirements;

		return eod;
	}
}
