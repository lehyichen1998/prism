"use client";

import * as React from "react";
import { DateRange } from "react-day-picker";

import { Button } from "@/components/ui/button";
import { Calendar, DateRangePreset } from "@/components/ui/date-range-calendar";
import { Label } from "@/components/ui/label";
import {
	Popover,
	PopoverContent,
	PopoverTrigger,
} from "@/components/ui/popover";
import { cn, formatDateToString } from "@/lib/utils";
import { CalendarIcon } from "lucide-react";
import DateRangeText from "./DateRangeText";

interface Props extends React.HTMLAttributes<HTMLDivElement> {
	defaultRange?: DateRange;
	onRangeSelected?: (range: DateRange) => void;
	nameFrom?: string;
	nameTo?: string;
	label?: string;
}

export default function DateRangePicker({
	className,
	defaultRange,
	nameFrom,
	nameTo,
	label,
	onRangeSelected,
}: Props) {
	const [range, setRange] = React.useState<DateRange | undefined>(defaultRange);

	const handleRangeSelected = (range: DateRange) => {
		const fromDateUtc = range?.from
			? new Date(
					range?.from?.getFullYear() || 0,
					range?.from?.getMonth() || 0,
					range?.from?.getDate() || 0,
					0,
					0,
					0,
					0
			  )
			: undefined;

		const toDateUtc = range?.to
			? new Date(
					range?.to?.getFullYear() || 0,
					range?.to?.getMonth() || 0,
					range?.to?.getDate() || 0,
					23,
					59,
					59,
					999
			  )
			: undefined;

		const rangeUtc = {
			from: fromDateUtc,
			to: toDateUtc,
		};

		setRange(rangeUtc);
		onRangeSelected?.(rangeUtc);
	};

	return (
		<div className="flex flex-col gap-2">
			{label && <Label htmlFor={nameFrom}>{label}</Label>}
			<div className={cn("grid gap-2", className)}>
				{range?.from && (
					<input
						value={formatDateToString(range.from)}
						name={nameFrom}
						type="hidden"
					/>
				)}
				{range?.to && (
					<input
						value={formatDateToString(range.to)}
						name={nameTo}
						type="hidden"
					/>
				)}
				<Popover>
					<PopoverTrigger asChild>
						<Button
							id="date"
							variant={"outline"}
							className={cn(
								"w-[250px] justify-start text-left font-semibold px-2",
								!range && "text-muted-foreground"
							)}
						>
							{range?.from ? (
								<DateRangeText range={range} />
							) : (
								<>
									<CalendarIcon className="mr-2 h-4 w-4" />
									<span>Pick a date</span>
								</>
							)}
						</Button>
					</PopoverTrigger>
					<PopoverContent className="w-auto p-0" align="start">
						<Calendar
							mode="range"
							defaultMonth={range?.from}
							selected={range}
							onSelect={handleRangeSelected}
							numberOfMonths={2}
							required={true}
							className="overflow-x-auto"
							dateRangePresets={
								[
									{
										label: "Today",
										range: { from: new Date(), to: new Date() },
									},
								] as DateRangePreset[]
							}
						/>
					</PopoverContent>
				</Popover>
			</div>
		</div>
	);
}
