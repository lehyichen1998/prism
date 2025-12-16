"use client";

import { createLiquiditySymbolMapping } from "@/actions/liquidity-actions";
import { SelectMenu } from "@/components/SelectMenu";
import { SubmitButton } from "@/components/SubmitButton";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { toast } from "@/components/ui/sonner";
import { LIQUIDITY_PROVIDERS } from "@/lib/constants";
import { useRouter } from "next/navigation";
import { useEffect } from "react";
import { useFormState } from "react-dom";

export const CreateLiquiditySymbolMappingForm = ({
	onSubmit,
}: {
	onSubmit: () => void;
}) => {
	const router = useRouter();

	const handleSubmit = createLiquiditySymbolMapping.bind(null);

	// @ts-ignore
	const [formState, action] = useFormState(handleSubmit, {
		success: undefined,
		error: undefined,
		newPath: undefined,
	});

	useEffect(() => {
		if (formState.success) {
			toast.success("Success", {
				description: `Liquidity symbol mapping successfully created.`,
			});

			if (formState.newPath) {
				router.push(formState.newPath);
			}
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
					<SelectMenu
						name="provider"
						items={Object.keys(LIQUIDITY_PROVIDERS).map((provider) => ({
							key: provider,
							value: LIQUIDITY_PROVIDERS[provider],
						}))}
					/>
				</div>
				<div className="flex flex-col gap-2">
					<Label className="font-semibold">Internal Symbol</Label>
					<Input name="symbol" />
				</div>
				<div className="flex flex-col gap-2">
					<Label className="font-semibold">Provider Symbol</Label>
					<Input name="providerSymbol" />
				</div>
				<SubmitButton>Save</SubmitButton>
			</div>
		</form>
	);
};
