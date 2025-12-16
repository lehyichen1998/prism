import { CashMovementReport } from "./cashMovementReport.mjs";

export class EodReport {
	constructor() {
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

	static fromAccountSummaryReport(existingEodReport, accountSummaryReport) {
		const eod = existingEodReport ?? new EodReport();

		eod.equity = accountSummaryReport.closingEquity;
		eod.balance = accountSummaryReport.closingBalance;
		eod.equityDayChange =
			accountSummaryReport.closingEquity -
			accountSummaryReport.openingBalance -
			accountSummaryReport.openingProfitAndLoss;
		eod.balanceDayChange =
			accountSummaryReport.closingBalance - accountSummaryReport.openingBalance;
		eod.tradePL = accountSummaryReport.realisedProfitAndLoss;
		eod.dividends = accountSummaryReport.dividends;
		eod.rollover =
			accountSummaryReport.closingProfitAndLoss -
			accountSummaryReport.openingProfitAndLoss;
		eod.financing = accountSummaryReport.financing;
		eod.commission = accountSummaryReport.commission;
		eod.adhocFees1 = accountSummaryReport.marketDataFees;
		eod.adhocFees2 = accountSummaryReport.apiFees;
		eod.marginUsed = accountSummaryReport.marginOnOpenPositions;

		return eod;
	}

	static fromBalanceReport(existingEodReport, balanceReport) {
		const eod = existingEodReport ?? new EodReport();

		eod.balance = balanceReport.closingBalance;
		eod.balanceDayChange =
			balanceReport.closingBalance - balanceReport.openingBalance;

		return eod;
	}

	static fromCashMovementsReport(existingEodReport, cashMovementsReport) {
		const eod = existingEodReport ?? new EodReport();

		const cashMovements = cashMovementsReport.map((record) =>
			CashMovementReport.fromCsvRecord(record)
		);

		const fee = cashMovements.find((movement) => movement.type === "Fee");
		if (fee != null) {
			eod.financing = fee.quantity;
		}

		const tradeSettlement = cashMovements.find(
			(movement) => movement.type === "FxTradeSettlement"
		);

		if (tradeSettlement != null) {
			eod.tradePL = tradeSettlement.quantity;
		}

		return eod;
	}

	static fromMarginReport(existingEodReport, marginReport) {
		const eod = existingEodReport ?? new EodReport();

		eod.equity = marginReport.marginEquity;
		eod.marginUsed = marginReport.marginRequirement;
		const openingBalance = eod.balance - eod.balanceDayChange;
		eod.equityDayChange =
			marginReport.marginEquity - openingBalance - marginReport.unrealisedPnL;

		return eod;
	}
}
