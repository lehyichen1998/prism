import { TradingSymbolSessions } from "@/types/trading-symbol-types";
import { z } from "zod";

export const UpdateSwapsSchema = async () => {
	return z.object({
		tradingSymbol: z.string()?.min(1, {
			message: "Trading symbol can't be empty",
		}),
		tradingPlatform: z.string()?.min(1, {
			message: "Trading platform can't be empty",
		}),
		swapType: z.string()?.min(1, {
			message: "Type can't be empty",
		}),
		askRate: z.string()?.min(1, {
			message: "Short rate can't be empty",
		}),
		bidRate: z.string()?.min(1, {
			message: "Long rate can't be empty",
		}),
	});
};

export const HolidaySetupSchema = async () => {
	return z
		.object({
			tradingSymbol: z.string(),
			security: z.string(),
			date: z.string()?.min(1, {
				message: "Date can't be empty",
			}),
			startTime: z.string()?.min(1, {
				message: "Start time can't be empty",
			}),
			endTime: z.string()?.min(1, {
				message: "End time can't be empty",
			}),
		})
		.refine(
			(form) => {
				if (form.tradingSymbol === "" && form.security === "") {
					return false;
				}

				return true;
			},
			{
				message: "Trading symbol or security is required",
				path: ["tradingSymbol"],
			}
		)
		.refine(
			(form) => {
				if (form.tradingSymbol === "" && form.security === "") {
					return false;
				}

				return true;
			},
			{
				message: "Trading symbol or security is required",
				path: ["security"],
			}
		);
};

export const SessionSchema = async () => {
	return z.object({
		tradingSymbol: z.string()?.min(1, {
			message: "Trading symbol can't be empty",
		}),
		sessions: z.string()?.min(1, { message: "Sessions can't be empty" }),
	});
};
