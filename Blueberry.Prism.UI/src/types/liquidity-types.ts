import { Guid } from "./helper-types";

export interface ABookRecord {
	symbol: string;
	netPosition: number;
}

export interface ABookRecords {
	[key: string]: ABookRecord[];
}

export interface LiquiditySymbolMapping {
	id: Guid;
	provider: string;
	symbol: string;
	providerSymbol: string;
	alertsEnabled: boolean;
}

export interface LiquiditySymbolMappingResponse {
	data: LiquiditySymbolMapping[];
	total: number;
}

export interface LiquidityMetric {
	balance: number;
	netExposure: number;
	nopLimit: number;
	nopUtilization: number;
	margin: number;
	marginUtilization: number;
	pnl: number;
	freeMoney: number;
}

export interface LiquidityMetrics {
	[key: string]: LiquidityMetric;
}

export interface LiquiditySymbolMultiplier {
	id: Guid;
	symbol: string;
	multiplier: number;
}

export interface LiquiditySymbolMultiplierResponse {
	data: LiquiditySymbolMultiplier[];
	total: number;
}
