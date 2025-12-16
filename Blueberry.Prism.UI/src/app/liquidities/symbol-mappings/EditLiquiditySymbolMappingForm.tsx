"use client";

import { updateLiquiditySymbolMapping } from "@/actions/liquidity-actions";
import { SubmitButton } from "@/components/SubmitButton";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { toast } from "@/components/ui/sonner";
import { Switch } from "@/components/ui/switch";
import { LiquiditySymbolMapping } from "@/types/liquidity-types";
import { useSearchParams } from "next/navigation";
import { useEffect } from "react";
import { useFormState } from "react-dom";

export const EditLiquiditySymbolMappingForm = ({
	liquidityMapping,
	onSubmit,
}: {
	liquidityMapping: LiquiditySymbolMapping;
	onSubmit: () => void;
}) => {
	const searchParams = useSearchParams();
	const page = Number(searchParams.get("page")) - 1 || 0;
	const pageSize = Number(searchParams.get("pageSize")) || 10;

	const handleSubmit = updateLiquiditySymbolMapping.bind(
		null,
		liquidityMapping.id,
		page,
		pageSize
	);

	// @ts-ignore
	const [formState, action] = useFormState(handleSubmit, {
		success: undefined,
		error: undefined,
	});

	useEffect(() => {
		if (formState.success) {
			toast.success("Success", {
				description: `Liquidity symbol mapping successfully updated.`,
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
					<Label className="font-semibold">Provider</Label>
					<p className="text-sm">{liquidityMapping.provider}</p>
				</div>
				<div className="flex flex-col gap-2">
					<Label className="font-semibold">Internal Symbol</Label>
					<p className="text-sm">{liquidityMapping.symbol}</p>
				</div>
				<div className="flex flex-col gap-2">
					<Label className="font-semibold">Provider Symbol</Label>
					<Input
						name="providerSymbol"
						defaultValue={liquidityMapping.providerSymbol}
					/>
				</div>
				<div className="flex flex-col gap-2">
					<Label className="font-semibold">Enable Alerts</Label>
					<Switch
						id="alertsEnabled"
						defaultChecked={liquidityMapping.alertsEnabled}
						onCheckedChange={(checked) => {
							const input = document.getElementById(
								"alertsEnabledInput"
							) as HTMLInputElement;
							if (input) input.value = checked.toString();
						}}
					/>
				</div>
				<input
					type="hidden"
					id="alertsEnabledInput"
					name="alertsEnabled"
					defaultValue={liquidityMapping.alertsEnabled.toString()}
				/>
				<SubmitButton>Save</SubmitButton>
			</div>
		</form>
	);
};
