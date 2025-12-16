import {
	TradingSymbolResponse,
	TradingSymbolSecurityResponse,
} from "@/types/trading-symbol-types";

type ComponentState = {
	isSubmitted: boolean;
	isReviewing: boolean;
	updateDefault: boolean;
	currentForm: FormData | null;
	forms: {
		id: number;
	}[];
	tradingSymbols: TradingSymbolResponse[];
	securities: TradingSymbolSecurityResponse[];
};

type ComponentAction =
	| {
			type: "SAVE_FORM_STATE";
			payload: FormData;
			tradingSymbols: TradingSymbolResponse[];
			securities: TradingSymbolSecurityResponse[];
	  }
	| { type: "START_REVIEW" }
	| { type: "SUBMIT" }
	| { type: "BACK_TO_EDIT" }
	| { type: "ADD_FORM" }
	| { type: "DELETE_FORM"; payload: { id: number } };

export function holidaySetupComponentReducer(
	state: ComponentState,
	action: ComponentAction
): ComponentState {
	switch (action.type) {
		case "SAVE_FORM_STATE":
			const formData = action.payload;
			const inputSymbols: string[] = [];
			const inputSecurities: string[] = [];
			formData.forEach(function (value, key) {
				if (key.includes("tradingSymbol")) {
					const symbols = (value as string)
						.split(",")
						.map((s) => s.trim())
						.filter((s) => s !== "");
					inputSymbols.push(...symbols);
				}

				if (key.includes("security")) {
					const securities = (value as string)
						.split(",")
						.map((s) => s.trim())
						.filter((s) => s !== "");
					inputSecurities.push(...securities);
				}
			});

			return {
				...state,
				currentForm: action.payload,
				tradingSymbols:
					inputSymbols.length > 0
						? action.tradingSymbols.filter((it) =>
								inputSymbols.some((symbol) => it.name.includes(symbol))
						  )
						: [],
				securities:
					inputSecurities.length > 0
						? action.securities.filter((it) =>
								inputSecurities.some((security) => it.name.includes(security))
						  )
						: [],
				updateDefault: false,
			};
		case "START_REVIEW":
			return {
				...state,
				isReviewing: true,
			};
		case "SUBMIT":
			return {
				...state,
				isReviewing: false,
				isSubmitted: true,
			};

		case "BACK_TO_EDIT":
			return {
				...state,
				isReviewing: false,
				updateDefault: true,
			};
		case "ADD_FORM":
			return {
				...state,
				forms: [...state.forms, { id: Date.now() }],
			};
		case "DELETE_FORM":
			return {
				...state,
				forms: state.forms.filter((form) => form.id !== action.payload.id),
			};
		default:
			return state;
	}
}
