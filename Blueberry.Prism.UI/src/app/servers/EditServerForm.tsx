"use client";

import { updateTradingServerForm } from "@/actions/trading-server-actions";
import { SubmitButton } from "@/components/SubmitButton";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { toast } from "@/components/ui/sonner";
import { Switch } from "@/components/ui/switch";
import { TradingServerResponse } from "@/types/trading-server-types";
import { useEffect } from "react";
import { useFormState } from "react-dom";

export const EditTradingServerForm = ({
	tradingServer,
	onSubmit,
}: {
	tradingServer: TradingServerResponse;
	onSubmit: () => void;
}) => {
	const handleSubmit = updateTradingServerForm.bind(null, tradingServer.id);

	// @ts-ignore
	const [formState, action] = useFormState(handleSubmit, {
		success: undefined,
		error: undefined,
	});

	useEffect(() => {
		if (formState.success) {
			toast.success("Success", {
				description: `Trading server successfully updated.`,
			});
		} else if (formState.error) {
			toast.error("Something went wrong", {
				description: formState.error,
			});
		}

		if (formState.success !== undefined) {
			onSubmit();
		}
	}, [formState]);

	return (
		<form action={action} className={"flex flex-col gap-4"}>
			<div className="grid gap-4">
				<div className="flex flex-col gap-2">
					<Label className="font-semibold">Free Memory Threshold</Label>
					<Input
						name="freeMemoryThreshold"
						type="number"
						defaultValue={tradingServer.freeMemoryThreshold}
					/>
				</div>
				<div className="flex flex-col gap-2">
					<Label className="font-semibold">Enable Alerts</Label>
					<Switch
						id="alertsEnabled"
						defaultChecked={tradingServer.alertsEnabled}
						onCheckedChange={(checked) => {
							const input = document.getElementById(
								"alertsEnabledInput"
							) as HTMLInputElement;
							if (input) input.value = checked.toString();
						}}
					/>
				</div>
				<div className="flex flex-col gap-2">
					<Label className="font-semibold">Status</Label>
					<Switch
						id="isActive"
						defaultChecked={tradingServer.isActive}
						onCheckedChange={(checked) => {
							const input = document.getElementById(
								"isActiveInput"
							) as HTMLInputElement;
							if (input) input.value = checked.toString();
						}}
					/>
				</div>
				<input
					type="hidden"
					id="alertsEnabledInput"
					name="alertsEnabled"
					defaultValue={tradingServer.alertsEnabled.toString()}
				/>
				<input
					type="hidden"
					id="isActiveInput"
					name="isActive"
					defaultValue={tradingServer.isActive.toString()}
				/>
				<SubmitButton>Save</SubmitButton>
			</div>
		</form>
	);
};
