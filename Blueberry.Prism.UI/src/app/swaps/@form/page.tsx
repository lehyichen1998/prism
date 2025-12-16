import { getTradingSymbols } from "@/actions/trading-symbol-actions";
import { TradingSymbolResponse } from "@/types/trading-symbol-types";
import { SwapUpdateComponent } from "./SwapUpdateComponent";

const fetchTradingSymbols = async (): Promise<TradingSymbolResponse[]> => {
	"use server";

	const response = await getTradingSymbols("/swaps");

	return response.data as TradingSymbolResponse[];
};

export default async function SwapUpdate() {
	const tradingSymbols = await fetchTradingSymbols();

	return (
		<>
			<SwapUpdateComponent tradingSymbols={tradingSymbols} />
		</>
	);
}
