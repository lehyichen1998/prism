import {
	getTradingSymbols,
	getTradingSymbolSecurities,
} from "@/actions/trading-symbol-actions";
import {
	TradingSymbolResponse,
	TradingSymbolSecurityResponse,
} from "@/types/trading-symbol-types";
import { HolidaySetupComponent } from "./HolidaySetupComponent";

const fetchTradingSymbols = async (): Promise<TradingSymbolResponse[]> => {
	"use server";

	const response = await getTradingSymbols("/holiday-setup");

	return response.data as TradingSymbolResponse[];
};

const fetchTradingSymbolSecurities = async (): Promise<
	TradingSymbolSecurityResponse[]
> => {
	"use server";

	const response = await getTradingSymbolSecurities("/holiday-setup");

	return response.data as TradingSymbolSecurityResponse[];
};

export default async function HolidaySetup() {
	const tradingSymbols = await fetchTradingSymbols();
	let tradingSymbolSecurities = await fetchTradingSymbolSecurities();

	if (tradingSymbols.length > 0) {
		const mt5Symbols = tradingSymbols.filter(
			(symbol) => symbol.tradingPlatform === "MT5"
		);
		const mt5Securities: TradingSymbolSecurityResponse[] = [];
		const uniqueNames = new Set<string>();

		for (const symbol of mt5Symbols) {
			const paths = symbol.path
				.split("\\")
				.reduce((acc: string[], _, index, arr) => {
					if (index === arr.length - 1) return acc;
					return [...acc, arr.slice(0, index + 1).join("\\")];
				}, []);
			const items = paths.length > 0 ? paths : [symbol.path.split("\\")[0]];

			items.forEach((item) => {
				if (!uniqueNames.has(`${item}-${symbol.tradingServer}`)) {
					uniqueNames.add(`${item}-${symbol.tradingServer}`);
					mt5Securities.push({
						name: item,
						tradingPlatform: "MT5",
						tradingServer: symbol.tradingServer,
					} as TradingSymbolSecurityResponse);
				}
			});
		}

		tradingSymbolSecurities = [...tradingSymbolSecurities, ...mt5Securities];
	}

	return (
		<>
			<HolidaySetupComponent
				tradingSymbols={tradingSymbols}
				securities={tradingSymbolSecurities}
			/>
		</>
	);
}
