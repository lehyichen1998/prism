type ComponentState = {
	isSubmitted: boolean;
	isReviewing: boolean;
	updateDefault: boolean;
	currentForm: FormData | null;
	forms: {
		id: number;
	}[];
};

type ComponentAction =
	| { type: "SAVE_FORM_STATE"; payload: FormData }
	| { type: "START_REVIEW" }
	| { type: "SUBMIT" }
	| { type: "BACK_TO_EDIT" };

export function sessionsComponentReducer(
	state: ComponentState,
	action: ComponentAction
): ComponentState {
	switch (action.type) {
		case "SAVE_FORM_STATE":
			return {
				...state,
				currentForm: action.payload,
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
		default:
			return state;
	}
}

type Session = {
	openHour: number;
	openMin: number;
	closeHour: number;
	closeMin: number;
};

type Sessions = {
	id: number;
	day?: number;
	quotes: Session[];
	trades: Session[];
};

type FormState = {
	sessions: Sessions[];
};

type FormAction =
	| { type: "INIT_SESSION"; payload: Sessions[] }
	| { type: "ADD_SESSION"; day?: number }
	| { type: "UPDATE_SESSION"; payload: { id: number; session: Sessions } }
	| { type: "DELETE_SESSION"; payload: { id: number } }
	| { type: "ADD_SESSION_QUOTE_TRADE"; payload: { id: number } }
	| {
			type: "UPDATE_SESSION_QUOTE";
			payload: {
				id: number;
				quoteIndex: number;
				field: "open" | "close";
				date: Date;
			};
	  }
	| {
			type: "UPDATE_SESSION_TRADE";
			payload: {
				id: number;
				tradeIndex: number;
				field: "open" | "close";
				date: Date;
			};
	  }
	| {
			type: "DELETE_SESSION_QUOTE_TRADE";
			payload: {
				id: number;
				quoteIndex: number;
			};
	  };

export function sessionsFormReducer(
	state: FormState,
	action: FormAction
): FormState {
	switch (action.type) {
		case "INIT_SESSION":
			return {
				...state,
				sessions: action.payload,
			};
		case "ADD_SESSION":
			return {
				...state,
				sessions: [
					...state.sessions,
					{
						id: Date.now(),
						day: action.day,
						quotes: [
							{
								openHour: 0,
								openMin: 0,
								closeHour: 0,
								closeMin: 0,
							},
						],
						trades: [
							{
								openHour: 0,
								openMin: 0,
								closeHour: 0,
								closeMin: 0,
							},
						],
					},
				],
			};
		case "UPDATE_SESSION":
			return {
				...state,
				sessions: state.sessions.map((session) =>
					session.id === action.payload.id ? action.payload.session : session
				),
			};
		case "DELETE_SESSION":
			return {
				...state,
				sessions: state.sessions.filter(
					(session) => session.id !== action.payload.id
				),
			};
		case "ADD_SESSION_QUOTE_TRADE":
			return {
				...state,
				sessions: state.sessions.map((session) =>
					session.id === action.payload.id
						? {
								...session,
								quotes: [
									...session.quotes,
									{
										openHour: 0,
										openMin: 0,
										closeHour: 0,
										closeMin: 0,
									},
								],
								trades: [
									...session.trades,
									{
										openHour: 0,
										openMin: 0,
										closeHour: 0,
										closeMin: 0,
									},
								],
						  }
						: session
				),
			};

		case "UPDATE_SESSION_QUOTE": {
			return {
				...state,
				sessions: state.sessions.map((session) =>
					session.id === action.payload.id
						? {
								...session,
								quotes: session.quotes.map((quote, quoteIndex) =>
									quoteIndex === action.payload.quoteIndex
										? {
												...quote,
												[`${action.payload.field}Hour`]:
													action.payload.date.getHours(),
												[`${action.payload.field}Min`]:
													action.payload.date.getMinutes(),
										  }
										: quote
								),
						  }
						: session
				),
			};
		}
		case "UPDATE_SESSION_TRADE": {
			return {
				...state,

				sessions: state.sessions.map((session) =>
					session.id === action.payload.id
						? {
								...session,
								trades: session.trades.map((trade, tradeIndex) =>
									tradeIndex === action.payload.tradeIndex
										? {
												...trade,
												[`${action.payload.field}Hour`]:
													action.payload.date.getHours(),
												[`${action.payload.field}Min`]:
													action.payload.date.getMinutes(),
										  }
										: trade
								),
						  }
						: session
				),
			};
		}
		case "DELETE_SESSION_QUOTE_TRADE": {
			return {
				...state,
				sessions: state.sessions.map((session) =>
					session.id === action.payload.id
						? {
								...session,
								quotes: session.quotes.filter(
									(_, quoteIndex) => quoteIndex !== action.payload.quoteIndex
								),
								trades: session.trades.filter(
									(_, tradeIndex) => tradeIndex !== action.payload.quoteIndex
								),
						  }
						: session
				),
			};
		}
		default:
			return state;
	}
}
