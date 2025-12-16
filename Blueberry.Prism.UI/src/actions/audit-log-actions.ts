"use server";

import { AuditLogResponse } from "@/types/audit-log-types";
import { callBackend } from "./call-backend";
import { Filters } from "@/types/pagination";
import { handleApiError } from "@/lib/error-handling";

export async function getAuditLogs(
	take: number = 1,
	skip: number = 0,
	filters: Filters,
	redirect: string = "/audit-logs"
) {
	if (filters.targetTypes === "All") {
		delete filters.targetTypes;
	}

	const response = await callBackend<AuditLogResponse>({
		method: "GET",
		path: "audit-logs",
		params: {
			take: take.toString(),
			skip: skip.toString(),
			...filters,
		},
	});

	if (!response.success) {
		handleApiError(response.error, redirect);
	}

	return response;
}
