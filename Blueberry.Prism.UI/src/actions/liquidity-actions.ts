"use server";

import { handleApiError } from "@/lib/error-handling";
import { Guid } from "@/types/helper-types";
import {
	ABookRecords,
	LiquidityMetrics,
	LiquiditySymbolMappingResponse,
	LiquiditySymbolMultiplierResponse,
} from "@/types/liquidity-types";
import { Filters } from "@/types/pagination";
import { revalidatePath } from "next/cache";
import { callBackend } from "./call-backend";

export async function getABookRecords(
	provider: string,
	redirect: string = "/liquidities/dashboard"
) {
	const response = await callBackend<ABookRecords>({
		method: "GET",
		path: "liquidities/a-book-records",
		params: {
			liquidityProvider: provider,
		},
	});

	if (!response.success) {
		handleApiError(response.error, "/liquidities/dashboard");
	}

	return response;
}

export async function getMetrics(
	provider: string,
	redirect: string = "/liquidities/dashboard"
) {
	const response = await callBackend<LiquidityMetrics>({
		method: "GET",
		path: "liquidities/metrics",
		params: {
			liquidityProvider: provider,
		},
	});

	if (!response.success) {
		handleApiError(response.error, redirect);
	}

	return response;
}

export async function getLiquiditySymbolMappings(
	take: number = 10,
	skip: number = 0,
	filters?: Filters,
	redirect: string = "/liquidities/symbol-mappings"
) {
	if (filters?.provider === "All") {
		delete filters.provider;
	}

	const response = await callBackend<LiquiditySymbolMappingResponse>({
		method: "GET",
		path: `liquidities/symbol-mappings`,
		params: {
			take: take.toString(),
			skip: skip.toString(),
			...(filters ?? {}),
		},
	});

	if (!response.success) {
		handleApiError(response.error, redirect);
	}

	return response;
}

export const updateLiquiditySymbolMapping = async (
	liquiditySymbolMappingId: Guid,
	pageIndex: number,
	pageSize: number,
	prevState: any,
	data: FormData
) => {
	const response = await callBackend({
		method: "PATCH",
		path: `liquidities/symbol-mappings/${liquiditySymbolMappingId}`,
		body: {
			providerSymbol: data.get("providerSymbol"),
			alertsEnabled: data.get("alertsEnabled") === "true",
		},
	});

	revalidatePath(
		`/liquidities/symbol-mappings?page=${pageIndex}&pageSize=${pageSize}`
	);

	return {
		success: response.success,
		error: response.error,
	};
};

export const createLiquiditySymbolMapping = async (
	prevState: any,
	data: FormData
) => {
	const response = await callBackend({
		method: "POST",
		path: `liquidities/symbol-mappings`,
		body: {
			provider: data.get("provider"),
			symbol: data.get("symbol"),
			providerSymbol: data.get("providerSymbol"),
		},
	});

	return {
		success: response.success,
		error: response.error,
		newPath: `/liquidities/symbol-mappings?provider=${data.get(
			"provider"
		)}&query=${data.get("symbol")}`,
	};
};

export async function getLiquiditySymbolMultipliers(
	take: number = 10,
	skip: number = 0,
	filters?: Filters,
	redirect: string = "/liquidities/symbol-multipliers"
) {
	const response = await callBackend<LiquiditySymbolMultiplierResponse>({
		method: "GET",
		path: `liquidities/symbol-multipliers`,
		params: {
			take: take.toString(),
			skip: skip.toString(),
			...(filters ?? {}),
		},
	});

	if (!response.success) {
		handleApiError(response.error, redirect);
	}

	return response;
}
