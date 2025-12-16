"use server";

import { handleApiError } from "@/lib/error-handling";
import { Guid } from "@/types/helper-types";
import { TradingServerResponse } from "@/types/trading-server-types";
import { revalidatePath } from "next/cache";
import { callBackend } from "./call-backend";

export async function getTradingServers() {
	const response = await callBackend<TradingServerResponse[]>({
		method: "GET",
		path: "trading-servers",
	});

	if (!response.success) {
		handleApiError(response.error, "/servers");
	}

	return response;
}

export const updateTradingServer = async (args: { value: any; id: string }) => {
	let action = args.value ? "enable" : "disable";
	const endpoint = `trading-servers/${args.id}/${action}`;

	revalidatePath(`/servers`);

	return await callBackend({
		method: "PATCH",
		path: endpoint,
	});
};

export const updateTradingServerForm = async (
	tradingServerId: Guid,
	prevState: any,
	data: FormData
) => {
	const endpoint = `trading-servers/${tradingServerId}`;

	const response = await callBackend({
		method: "PATCH",
		path: endpoint,
		body: {
			freeMemoryThreshold: Number(data.get("freeMemoryThreshold")),
			isActive: data.get("isActive") === "true",
			alertsEnabled: data.get("alertsEnabled") === "true",
		},
	});

	revalidatePath(`/servers`);

	return {
		success: response.success,
		error: response.error,
	};
};
