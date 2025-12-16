"use client";

import {
	HolidaySetupFormData,
	HolidaySetupFormState,
} from "@/actions/trading-symbol-actions";
import { SelectMultiple } from "@/components/SelectMultiple";
import { TimePicker } from "@/components/TimePicker";
import { DatePickerWrapper } from "@/components/ui/date-picker-wrapper";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
	TradingSymbolResponse,
	TradingSymbolSecurityResponse,
} from "@/types/trading-symbol-types";
import { useEffect, useState } from "react";

export const HolidaySetupForm = ({
	id,
	tradingSymbols,
	securities,
	formState,
	reviewData,
}: {
	id: string;
	tradingSymbols: TradingSymbolResponse[];
	securities: TradingSymbolSecurityResponse[];
	formState: HolidaySetupFormState;
	reviewData?: HolidaySetupFormData | null;
}) => {
	const [startTime, setStartTime] = useState<Date | undefined>(undefined);
	const [endTime, setEndTime] = useState<Date | undefined>(undefined);

	useEffect(() => {
		if (!reviewData) return;

		const parseTime = (timeStr?: string) => {
			if (!timeStr) return undefined;
			const [hours, minutes] = timeStr.split(":");
			const date = new Date();
			date.setHours(parseInt(hours));
			date.setMinutes(parseInt(minutes));
			return date;
		};

		setStartTime(parseTime(reviewData.startTime));
		setEndTime(parseTime(reviewData.endTime));
	}, [reviewData]);

	return (
		<>
			<div className="flex flex-col gap-1">
				<Label>Securities</Label>
				<SelectMultiple
					name={`${id}-security`}
					items={securities
						.map((item) => item.name.split(".")[0])
						.filter((name, index, array) => array.indexOf(name) === index)
						.map((name) => ({
							key: name,
							value: name,
						}))}
					defaultValue={
						reviewData && reviewData.security && reviewData.security.length > 0
							? reviewData.security.split(",").map((security) => ({
									key: security.trim(),
									value: security.trim(),
							  }))
							: undefined
					}
					errorMessage={formState.error?.security}
				/>
			</div>

			<div className="flex flex-col gap-1">
				<Label>Trading Symbol</Label>
				<SelectMultiple
					name={`${id}-tradingSymbol`}
					items={tradingSymbols
						.map((item) => item.name.split(".")[0])
						.filter((name, index, array) => array.indexOf(name) === index)
						.map((name) => ({
							key: name,
							value: name,
						}))}
					defaultValue={
						reviewData &&
						reviewData.tradingSymbol &&
						reviewData.tradingSymbol.length > 0
							? reviewData.tradingSymbol.split(",").map((symbol) => ({
									key: symbol.trim(),
									value: symbol.trim(),
							  }))
							: undefined
					}
					errorMessage={formState.error?.tradingSymbol}
				/>
			</div>

			<div className="flex flex-col gap-1">
				<Label>Description</Label>
				<Input
					name={`${id}-description`}
					defaultValue={reviewData?.description}
				/>
			</div>

			<div className="flex flex-col gap-1">
				<Label>Date</Label>
				<DatePickerWrapper
					dateInput={reviewData?.date ?? new Date().toLocaleDateString("en-US")}
					name={`${id}-date`}
				/>
			</div>

			<div className="grid grid-cols-2 gap-x-4">
				<div className="flex flex-col gap-1">
					<Label>Start Time</Label>
					<TimePicker
						date={startTime}
						setDate={setStartTime}
						name={`${id}-startTime`}
					/>
				</div>
				<div className="flex flex-col gap-1">
					<Label>End Time</Label>
					<TimePicker
						date={endTime}
						setDate={setEndTime}
						name={`${id}-endTime`}
					/>
				</div>
			</div>
		</>
	);
};
