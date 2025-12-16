"use server";

import { handleApiError } from "@/lib/error-handling";
import { buildFormData } from "@/lib/utils";
import {
	HolidaySetupSchema,
	SessionSchema,
	UpdateSwapsSchema,
} from "@/schemas/trading-symbol-schema";
import {
	TradingSymbolResponse,
	TradingSymbolSecurityResponse,
	TradingSymbolSessions,
} from "@/types/trading-symbol-types";
import { callBackend } from "./call-backend";

const TRADING_PLATFORMS = ["MT4", "MT5"];

export type SwapFormData = {
	id: number;
	tradingSymbol: string;
	tradingPlatform: string;
	swapType: string;
	askRate: string;
	bidRate: string;
	date: string;
};

export type SwapFormState = {
	id?: number;
	success: boolean | undefined;
	error?: {
		general?: string;
		tradingSymbol?: string;
		tradingPlatform?: string;
		swapType?: string;
		askRate?: string;
		bidRate?: string;
	};
};

export type SwapUpdateFormStatus = {
	tradingSymbol: string;
	tradingPlatform: string;
	status: "pending" | "submitting" | "success" | "error";
	error?: string;
};

export type HolidaySetupFormStatus = {
	tradingSymbol: string | undefined;
	security: string | undefined;
	tradingPlatform: string;
	tradingServer: string;
	status: "pending" | "submitting" | "success" | "error";
	error?: string;
};

export type HolidaySetupFormData = {
	id: number;
	tradingSymbol: string | undefined;
	security: string | undefined;
	tradingPlatform: string;
	tradingServer: string;
	description?: string | undefined;
	date: string;
	startTime: string;
	endTime: string;
};

export type HolidaySetupFormState = {
	id?: number;
	success: boolean | undefined;
	error?: {
		general?: string;
		tradingSymbol?: string;
		security?: string;
		date?: string;
		startTime?: string;
		endTime?: string;
	};
};

export type SessionFormState = {
	id?: number;
	success: boolean | undefined;
	error?: {
		tradingSymbol?: string;
		sessions?: string;
		quoteTradeSessions?: {
			key?: string;
			error?: string;
		}[];
	};
};

export type SessionFormData = {
	id: number;
	tradingSymbol: string | undefined;
	tradingPlatform: string;
	quoteSessions: TradingSymbolSessions[];
	tradeSessions: TradingSymbolSessions[];
};

export type SessionFormStatus = {
	tradingSymbol: string | undefined;
	tradingPlatform: string;
	status: "pending" | "submitting" | "success" | "error";
	error?: string;
};

function getFormIds(formData: FormData): number[] {
	const body = buildFormData(formData);
	return Array.from(
		new Set(Object.keys(body).map((key) => Number(key.split("-")[0])))
	);
}

function getFormFields(
	body: Record<string, string>,
	id: number
): Record<string, string> {
	const fields: Record<string, string> = {};
	Object.entries(body).forEach(([key, value]) => {
		if (key.startsWith(`${id}-`)) {
			const fieldName = key.split("-")[1];
			if (key.includes("hours")) {
				const hours = body[`${id}-${fieldName}-hours`];
				const minutes = body[`${id}-${fieldName}-minutes`];
				fields[fieldName] = `${hours}:${minutes}`;
			} else if (
				!fieldName.includes("endTime") &&
				!fieldName.includes("startTime")
			) {
				fields[fieldName] = value;
			}
		}
	});
	return fields;
}

function getSessionFormFields(
	body: Record<string, string>,
	id: number
): Record<string, string> {
	const fields: Record<string, string> = {};

	const quoteSessions: any[] = [];
	const tradeSessions: any[] = [];

	Object.entries(body).forEach(([key, value]) => {
		if (key.startsWith(`${id}-`)) {
			if (!key.includes("quotes") && !key.includes("trades")) {
				const fieldName = key.split("-")[1];
				fields[fieldName] = value;
				return;
			}

			if (key.includes("-open-hours") || key.includes("-close-hours")) {
				const parts = key.split("-");
				const sessionType = parts[1];
				const sessionId = parseInt(parts[2]);
				const sessionIndex = parseInt(parts[3]);
				const dayIndex = parseInt(parts[5]);
				const isOpen = parts[6] === "open";

				const hoursValue = value;
				const minutesKey = key.replace("-hours", "-minutes");
				const minutesValue = body[minutesKey];

				const targetArray =
					sessionType === "quotes" ? quoteSessions : tradeSessions;
				if (!targetArray[dayIndex]) {
					targetArray[dayIndex] = {
						dayofWeek: dayIndex,
						key: `${id}-sessions-${sessionId}`,
						sessions: [{}],
					};
				}

				if (isOpen) {
					targetArray[dayIndex].sessions[sessionIndex] = {
						...targetArray[dayIndex].sessions[sessionIndex],
						openHour: parseInt(hoursValue),
						openMin: parseInt(minutesValue),
					};
				} else {
					targetArray[dayIndex].sessions[sessionIndex] = {
						...targetArray[dayIndex].sessions[sessionIndex],
						closeHour: parseInt(hoursValue),
						closeMin: parseInt(minutesValue),
					};
				}
			}
		}
	});

	if (quoteSessions.length > 0) {
		fields.quoteSessions = JSON.stringify(quoteSessions.filter(Boolean));
	}
	if (tradeSessions.length > 0) {
		fields.tradeSessions = JSON.stringify(tradeSessions.filter(Boolean));
	}

	return fields;
}

function getChildSymbols(
	tradingSymbols: TradingSymbolResponse[],
	parentSymbol: string,
	tradingPlatform: string,
	tradingServer?: string
): string[] {
	return tradingSymbols
		.filter((symbol) =>
			tradingServer
				? symbol.tradingServer === tradingServer
				: symbol.tradingPlatform === tradingPlatform
		)
		.map((symbol) => symbol.name)
		.filter(
			(name) => name.startsWith(parentSymbol + ".") && name !== parentSymbol
		);
}

export async function getTradingSymbols(redirect: string = "/") {
	const response = await callBackend({
		method: "GET",
		path: "trading-symbols",
	});

	if (!response.success) {
		handleApiError(response.error, redirect);
	}

	return response;
}

export async function getTradingSymbolSecurities(redirect: string = "/") {
	const response = await callBackend({
		method: "GET",
		path: "trading-symbols/securities",
	});

	if (!response.success) {
		handleApiError(response.error, redirect);
	}

	return response;
}

export async function validateSwaps(
	prevState: SwapFormState[],
	formData: FormData
): Promise<SwapFormState[]> {
	const body = buildFormData(formData);
	const formIds = getFormIds(formData);
	const schema = await UpdateSwapsSchema();
	const formStates: SwapFormState[] = [];
	const symbolPlatformMap = new Map<string, number>();

	for (const id of formIds) {
		const fields = getFormFields(body, id);
		const validation = schema.safeParse(fields);

		if (!validation.success) {
			const errors = validation.error.flatten().fieldErrors;
			formStates.push({
				id,
				success: false,
				error: {
					tradingSymbol: errors.tradingSymbol?.[0],
					tradingPlatform: errors.tradingPlatform?.[0],
					swapType: errors.swapType?.[0],
					askRate: errors.askRate?.[0],
					bidRate: errors.bidRate?.[0],
				},
			});
			continue;
		}

		const key = `${fields.tradingSymbol}-${fields.tradingPlatform}`;
		if (symbolPlatformMap.has(key)) {
			const error = {
				tradingSymbol: "Trading symbol and platform combination must be unique",
			};
			const prevIndex = symbolPlatformMap.get(key)!;
			formStates[prevIndex] = {
				...formStates[prevIndex],
				success: false,
				error,
			};
			formStates.push({ id, success: false, error });
		} else {
			symbolPlatformMap.set(key, formStates.length);
			formStates.push({ id, success: true });
		}
	}

	return formStates;
}

export async function buildSwaps(
	tradingSymbols: TradingSymbolResponse[],
	prevState: SwapFormData[],
	formData: FormData
): Promise<SwapFormData[]> {
	const body = buildFormData(formData);
	const formIds = getFormIds(formData);
	const swapFormData: SwapFormData[] = [];

	for (const id of formIds) {
		const fields = getFormFields(body, id);
		const formData = { ...fields, id } as SwapFormData;

		const inputPlatforms = fields.tradingPlatform
			.split(",")
			.map((s) => s.trim());

		for (const platform of inputPlatforms) {
			swapFormData.push({ ...formData, tradingPlatform: platform });

			const childSymbols = getChildSymbols(
				tradingSymbols,
				fields.tradingSymbol,
				platform
			);

			for (const childSymbol of childSymbols) {
				swapFormData.push({
					...formData,
					tradingSymbol: childSymbol,
					tradingPlatform: platform,
				});
			}
		}
	}

	return swapFormData;
}

export async function updateSwaps(
	prevState: SwapUpdateFormStatus,
	formData: SwapFormData
): Promise<SwapUpdateFormStatus> {
	const response = await callBackend({
		method: "POST",
		path: "trading-symbols/swap",
		body: formData,
	});

	return {
		tradingSymbol: formData.tradingSymbol,
		tradingPlatform: formData.tradingPlatform,
		status: response.success ? "success" : "error",
		error: response.error,
	};
}

export async function validateHolidaySetup(
	prevState: HolidaySetupFormState[],
	formData: FormData
): Promise<HolidaySetupFormState[]> {
	const body = buildFormData(formData);
	const formIds = getFormIds(formData);
	const schema = await HolidaySetupSchema();
	const formStates: HolidaySetupFormState[] = [];

	for (const id of formIds) {
		const fields = getFormFields(body, id);
		const validation = schema.safeParse(fields);

		if (!validation.success) {
			const errors = validation.error.flatten().fieldErrors;
			formStates.push({
				id,
				success: false,
				error: {
					tradingSymbol: errors.tradingSymbol?.[0],
					security: errors.security?.[0],
					date: errors.date?.[0],
					startTime: errors.startTime?.[0],
					endTime: errors.endTime?.[0],
				},
			});
			continue;
		}

		formStates.push({ id, success: true });
	}

	return formStates;
}

export async function buildHolidaySetup(
	tradingSymbols: TradingSymbolResponse[],
	securities: TradingSymbolSecurityResponse[],
	prevState: HolidaySetupFormData[],
	formData: FormData
): Promise<HolidaySetupFormData[]> {
	const body = buildFormData(formData);
	const formIds = getFormIds(formData);
	const holidaySetupFormData: HolidaySetupFormData[] = [];

	for (const id of formIds) {
		const fields = getFormFields(body, id);
		const formData = { ...fields, id } as HolidaySetupFormData;

		const inputSymbols = fields.tradingSymbol.split(",").map((s) => s.trim());
		const serverNames = Array.from(
			new Set(tradingSymbols.map((ts) => ts.tradingServer))
		);
		const tradingServers = serverNames.map((server) => {
			const platform = tradingSymbols.find(
				(ts) => ts.tradingServer === server
			)?.tradingPlatform;
			return {
				server,
				platform,
			} as { server: string; platform: string };
		});

		for (const symbol of inputSymbols) {
			for (const server of tradingServers) {
				if (
					!tradingSymbols.find(
						(ts) => ts.name === symbol && ts.tradingServer === server.server
					)
				) {
					continue;
				}

				const symbolFormData = {
					...formData,
					security: undefined,
					tradingSymbol: symbol,
					tradingServer: server.server,
					tradingPlatform: server.platform,
				};
				holidaySetupFormData.push(symbolFormData);

				const childSymbols = getChildSymbols(
					tradingSymbols,
					symbol,
					server.platform,
					server.server
				);

				for (const childSymbol of childSymbols) {
					if (
						!tradingSymbols.find(
							(ts) =>
								ts.name === childSymbol && ts.tradingServer === server.server
						)
					) {
						continue;
					}
					holidaySetupFormData.push({
						...symbolFormData,
						tradingSymbol: childSymbol,
					});
				}
			}
		}

		const inputSecurities = fields.security.split(",").map((s) => s.trim());

		for (const security of inputSecurities) {
			for (const server of tradingServers) {
				if (
					!securities.find(
						(ts) => ts.name === security && ts.tradingServer === server.server
					)
				) {
					continue;
				}

				holidaySetupFormData.push({
					...formData,
					tradingSymbol: undefined,
					security,
					tradingPlatform: server.platform,
					tradingServer: server.server,
				});
			}
		}
	}

	return holidaySetupFormData;
}

export async function createHoliday(
	prevState: HolidaySetupFormStatus,
	formData: HolidaySetupFormData
): Promise<HolidaySetupFormStatus> {
	const response = await callBackend({
		method: "POST",
		path: "trading-symbols/holiday",
		body: formData,
	});

	return {
		tradingSymbol: formData.tradingSymbol,
		tradingServer: formData.tradingServer,
		security: formData.security,
		tradingPlatform: formData.tradingPlatform,
		status: response.success ? "success" : "error",
		error: response.error,
	};
}

export async function validateSessions(
	prevState: SessionFormState[],
	formData: FormData
): Promise<SessionFormState[]> {
	const body = buildFormData(formData);
	const formIds = getFormIds(formData);
	const schema = await SessionSchema();
	const formStates: SessionFormState[] = [];

	for (const id of formIds) {
		const fields = getSessionFormFields(body, id);
		const validation = schema.safeParse(fields);

		if (!validation.success) {
			const errors = validation.error.flatten().fieldErrors;
			const sessionError =
				errors.sessions?.[0] == "Required"
					? "There must be at least one session"
					: errors.sessions?.[0];
			formStates.push({
				id,
				success: false,
				error: {
					tradingSymbol: errors.tradingSymbol?.[0],
					sessions: sessionError,
				},
			});

			continue;
		}

		const invalidQuotes = [];
		if (fields.quoteSessions) {
			const quoteSessions = JSON.parse(
				fields.quoteSessions
			) as TradingSymbolSessions[];

			for (const quoteSession of quoteSessions) {
				if (
					quoteSession.sessions.some(
						(s) => s.openHour * 60 + s.openMin > s.closeHour * 60 + s.closeMin
					)
				) {
					invalidQuotes.push(quoteSession);
				}
			}
		}

		if (fields.tradeSessions) {
			const tradeSessions = JSON.parse(
				fields.tradeSessions
			) as TradingSymbolSessions[];

			for (const tradeSession of tradeSessions) {
				if (
					tradeSession.sessions.some(
						(s) => s.openHour * 60 + s.openMin > s.closeHour * 60 + s.closeMin
					)
				) {
					invalidQuotes.push(tradeSession);
				}
			}
		}

		if (invalidQuotes.length > 0) {
			formStates.push({
				id,
				success: false,
				error: {
					quoteTradeSessions: invalidQuotes.map((quote) => ({
						key: quote.key,
						error:
							"Some sessions are invalid. Open time must be before close time.",
					})),
				},
			});

			continue;
		}

		formStates.push({ id, success: true });
	}

	return formStates;
}

export async function buildSessions(
	tradingSymbols: TradingSymbolResponse[],
	prevState: SessionFormData[],
	formData: FormData
): Promise<SessionFormData[]> {
	const body = buildFormData(formData);
	const formIds = getFormIds(formData);
	const sessionFormData: SessionFormData[] = [];

	for (const id of formIds) {
		const fields = getSessionFormFields(body, id);
		const formData = { ...fields, id } as SessionFormData;

		const inputSymbols = fields.tradingSymbol.split(",").map((s) => s.trim());

		for (const symbol of inputSymbols) {
			for (const tradingPlatform of TRADING_PLATFORMS) {
				if (
					!tradingSymbols.find(
						(ts) => ts.name === symbol && ts.tradingPlatform === tradingPlatform
					)
				) {
					continue;
				}

				const quoteSessions = JSON.parse(
					fields.quoteSessions
				) as TradingSymbolSessions[];
				const tradeSessions = JSON.parse(
					fields.tradeSessions
				) as TradingSymbolSessions[];

				const symbolFormData = {
					...formData,
					tradingSymbol: symbol,
					tradingPlatform,
					quoteSessions,
					tradeSessions,
				};
				sessionFormData.push(symbolFormData);

				const childSymbols = getChildSymbols(
					tradingSymbols,
					symbol,
					tradingPlatform
				);
				for (const childSymbol of childSymbols) {
					if (
						!tradingSymbols.find(
							(ts) =>
								ts.name === childSymbol &&
								ts.tradingPlatform === tradingPlatform
						)
					) {
						continue;
					}
					sessionFormData.push({
						...symbolFormData,
						tradingSymbol: childSymbol,
					});
				}
			}
		}
	}

	return sessionFormData;
}

export async function updateSessions(
	prevState: SessionFormStatus,
	formData: SessionFormData
): Promise<SessionFormStatus> {
	const response = await callBackend({
		method: "POST",
		path: "trading-symbols/sessions",
		body: formData,
	});

	return {
		tradingSymbol: formData.tradingSymbol,
		tradingPlatform: formData.tradingPlatform,
		status: response.success ? "success" : "error",
		error: response.error,
	};
}
