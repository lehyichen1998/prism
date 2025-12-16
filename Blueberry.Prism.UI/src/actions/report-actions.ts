"use server";

import { callBackend } from "./call-backend";

export type EodReportStatus = {
	reportKey: string;
	status: null | "pending" | "retrieving" | "success" | "error";
	error?: string;
};

export async function generateEodReport(
	reportKey: string,
	from: string,
	to: string,
	currentFile?: string | null
) {
	if (reportKey === "Charges") {
		const chargesResponse = await callBackend<string>({
			method: "GET",
			path: "reports/charges",
			responseType: "string",
			params: {
				fromTime: from,
				...(currentFile && { currentFile }),
			},
		});

		return {
			data: chargesResponse.data,
			status: chargesResponse.success ? "success" : "error",
			error: chargesResponse.error,
		};
	}

	const response = await callBackend<string>({
		method: "GET",
		path: "reports/eod",
		responseType: "string",
		params: {
			liquidityProvider: reportKey,
			fromTime: from,
			toTime: to,
			...(currentFile && { currentFile }),
		},
	});

	return {
		data: response.data,
		status: response.success ? "success" : "error",
		error: response.error,
	};
}

export async function downloadReport(fileId: string): Promise<{
	data?: string;
	filename?: string;
	contentType?: string;
	status: "success" | "error";
	error?: string;
}> {
	const response = await callBackend({
		method: "GET",
		path: "reports/download",
		responseType: "blob",
		params: {
			fileId,
		},
	});

	if (!response.success) {
		return {
			status: "error",
			error: response.error,
		};
	}

	const result = response.data as Response;
	const blob = await result.blob();
	const contentDisposition = result.headers.get("Content-Disposition");
	let filename = `export.xlsx`;

	if (contentDisposition) {
		const filenameMatch = contentDisposition.match(
			/filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/
		);
		if (filenameMatch && filenameMatch[1]) {
			filename = filenameMatch[1].replace(/['"]/g, "");
			filename = decodeURIComponent(filename);
		}
	}

	const contentType =
		result.headers.get("Content-Type") || "application/octet-stream";

	const buffer = await blob.arrayBuffer();
	const base64 = Buffer.from(buffer).toString("base64");

	return { status: "success", data: base64, filename, contentType };
}
