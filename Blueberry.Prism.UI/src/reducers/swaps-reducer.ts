import { TradingSymbolResponse } from "@/types/trading-symbol-types";

type ComponentState = {
	isSubmitted: boolean;
	isReviewing: boolean;
	updateDefault: boolean;
	currentForm: FormData | null;
	forms: {
		id: number;
	}[];
	tradingSymbols: TradingSymbolResponse[];
};

type ComponentAction =
	| {
			type: "SAVE_FORM_STATE";
			payload: FormData;
			tradingSymbols: TradingSymbolResponse[];
	  }
	| { type: "START_REVIEW" }
	| { type: "SUBMIT" }
	| { type: "BACK_TO_EDIT" }
	| { type: "ADD_FORM" }
	| { type: "DELETE_FORM"; payload: { id: number } };

export function swapsComponentReducer(
	state: ComponentState,
	action: ComponentAction
): ComponentState {
	switch (action.type) {
		case "SAVE_FORM_STATE":
			const formData = action.payload;
			const inputSymbols: string[] = [];
			formData.forEach(function (value, key) {
				if (key.includes("tradingSymbol")) {
					inputSymbols.push(value as string);
				}
			});
			const tradingSymbols = action.tradingSymbols.filter((it) =>
				inputSymbols.some((symbol) => it.name.includes(symbol))
			);

			return {
				...state,
				currentForm: action.payload,
				tradingSymbols,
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
