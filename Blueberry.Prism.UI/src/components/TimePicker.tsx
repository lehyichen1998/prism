"use client";

import { Label } from "@/components/ui/label";
import { TimePickerInput } from "@/components/ui/time-picker-input";
import * as React from "react";

interface TimePickerProps {
	date: Date | undefined;
	setDate: (date: Date | undefined) => void;
	name: string;
	customLabel?: string;
}

export function TimePicker({
	date,
	setDate,
	name,
	customLabel,
}: TimePickerProps) {
	const minuteRef = React.useRef<HTMLInputElement>(null);
	const hourRef = React.useRef<HTMLInputElement>(null);
	const secondRef = React.useRef<HTMLInputElement>(null);

	return (
		<div className="flex flex-col align-center gap-2">
			{customLabel && <Label className="text-xs">{customLabel}</Label>}
			<div className="flex gap-2">
				<div className="grid gap-1 text-center">
					{!customLabel && (
						<Label htmlFor="hours" className="text-xs">
							Hours
						</Label>
					)}
					<TimePickerInput
						picker="hours"
						name={`${name}-hours`}
						date={date}
						setDate={setDate}
						ref={hourRef}
						onRightFocus={() => minuteRef.current?.focus()}
					/>
				</div>
				<div className="grid gap-1 text-center">
					{!customLabel && (
						<Label htmlFor="minutes" className="text-xs">
							Minutes
						</Label>
					)}
					<TimePickerInput
						picker="minutes"
						date={date}
						setDate={setDate}
						ref={minuteRef}
						name={`${name}-minutes`}
						onLeftFocus={() => hourRef.current?.focus()}
						onRightFocus={() => secondRef.current?.focus()}
					/>
				</div>
			</div>
		</div>
	);
}
