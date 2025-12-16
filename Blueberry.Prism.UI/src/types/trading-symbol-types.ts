export type TradingSymbolResponse = {
	name: string;
	path: string;
	tradingPlatform: string;
	tradingServer: string;
};

export type TradingSymbolSecurityResponse = {
	name: string;
	tradingPlatform: string;
	description: string;
	tradingServer: string;
};

export type TradingSymbolSession = {
	openHour: number;
	openMin: number;
	closeHour: number;
	closeMin: number;
};

export type TradingSymbolSessions = {
	key: string;
	dayofWeek: number;
	sessions: TradingSymbolSession[];
};
