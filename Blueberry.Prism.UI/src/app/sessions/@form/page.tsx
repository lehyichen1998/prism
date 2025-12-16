import {
	getTradingSymbols
} from "@/actions/trading-symbol-actions";
import {
	TradingSymbolResponse
} from "@/types/trading-symbol-types";
import { SessionsComponent } from "./SessionsComponent";

const fetchTradingSymbols = async (): Promise<TradingSymbolResponse[]> => {
	"use server";

	const response = await getTradingSymbols("/sessions");

	return response.data as TradingSymbolResponse[];
};

export default async function HolidaySetup() {
	const tradingSymbols = await fetchTradingSymbols();

	return (
		<>
			<SessionsComponent tradingSymbols={tradingSymbols} />
		</>
	);
}
