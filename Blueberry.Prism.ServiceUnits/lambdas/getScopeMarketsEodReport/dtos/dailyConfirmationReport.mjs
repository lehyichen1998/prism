export class DailyConfirmationReport {
	constructor() {
		this.previousLedgerBalance = 0;
		this.previousEquity = 0;
		this.balance = 0;
		this.equity = 0;
		this.floatingPnl = 0;
		this.marginRequirements = 0;
		this.closedTradePnl = 0;
	}

	static fromEmailHtml($) {
		const report = new DailyConfirmationReport();
		const fieldMappings = {
			"Previous Ledger Balance:": "previousLedgerBalance",
			"Previous Equity:": "previousEquity",
			"Balance:": "balance",
			"Equity:": "equity",
			"Floating P/L:": "floatingPnl",
			"Margin Requirements:": "marginRequirements",
			"Closed Trade P/L:": "closedTradePnl",
		};

		$("td").each((i, el) => {
			const text = $(el).text().trim();
			const fieldName = fieldMappings[text];

			if (fieldName) {
				const nextTd = $(el).next("td");
				const value = nextTd.text().trim();
				try {
					const floatValue = parseFloat(value);
					if (isNaN(floatValue)) {
						return;
					}
					report[fieldName] = floatValue;
				} catch (error) {}
			}
		});

		return report;
	}
}
