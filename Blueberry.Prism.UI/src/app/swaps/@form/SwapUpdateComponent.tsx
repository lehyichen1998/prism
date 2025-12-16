"use client";

import {
	buildSwaps,
	SwapFormData,
	SwapFormState,
	validateSwaps,
} from "@/actions/trading-symbol-actions";
import { SimpleButton } from "@/components/SimpleButton";
import { TransitionButton } from "@/components/TransitionButton";
import { Button } from "@/components/ui/button";
import { swapsComponentReducer } from "@/reducers/swaps-reducer";
import { TradingSymbolResponse } from "@/types/trading-symbol-types";
import { useEffect, useReducer, useTransition } from "react";
import { useFormState } from "react-dom";
import { SwapUpdateForm } from "./SwapUpdateForm";
import { SwapUpdateReview } from "./SwapUpdateReview";
import { SwapUpdateStatus } from "./SwapUpdateStatus";

export const SwapUpdateComponent = ({
	tradingSymbols,
}: {
	tradingSymbols: TradingSymbolResponse[];
}) => {
	const [componentState, dispatch] = useReducer(swapsComponentReducer, {
		isSubmitted: false,
		isReviewing: false,
		updateDefault: false,
		currentForm: null,
		forms: [{ id: Date.now() }],
		tradingSymbols: tradingSymbols,
	});

	const [pending, startTransition] = useTransition();

	const addForm = () => {
		dispatch({ type: "ADD_FORM" });
	};

	const deleteForm = (id: number) => {
		if (componentState.forms.length <= 1) return;
		dispatch({ type: "DELETE_FORM", payload: { id } });
	};

	const handleReview = (e: React.FormEvent<HTMLFormElement>) => {
		e.preventDefault();
		const formData = new FormData(e.currentTarget);
		dispatch({
			type: "SAVE_FORM_STATE",
			payload: formData,
			tradingSymbols: tradingSymbols,
		});

		startTransition(() => {
			validateAction(formData);
		});
	};

	const handleSubmit = () => {
		dispatch({ type: "SUBMIT" });
	};

	const [formState, validateAction] = useFormState<SwapFormState[], FormData>(
		validateSwaps,
		[{ success: undefined, error: undefined }]
	);

	const [reviewData, buildSwapsAction] = useFormState<SwapFormData[], FormData>(
		buildSwaps.bind(null, componentState.tradingSymbols),
		[]
	);

	const tradingPlatforms = ["MT4", "MT5"];
	const swapTypes = ["Points", "Money"];
	// TODO (KC): Get available platforms from API

	useEffect(() => {
		if (formState.length > 0 && componentState.currentForm) {
			const isValidForReview = formState.every(
				(state) => state.success === true
			);

			if (isValidForReview) {
				startTransition(() => {
					buildSwapsAction(componentState.currentForm!);
				});
			}
		}
	}, [formState]);

	useEffect(() => {
		if (reviewData.length > 0) {
			dispatch({ type: "START_REVIEW" });
		}
	}, [reviewData]);

	return (
		<div className="w-full">
			{!componentState.isReviewing && !componentState.isSubmitted && (
				<form className="flex flex-col gap-8 w-full" onSubmit={handleReview}>
					{componentState.forms.map((form) => (
						<div key={form.id} className="flex flex-col gap-4 w-full">
							<SwapUpdateForm
								id={`${form.id}`}
								tradingSymbols={tradingSymbols}
								tradingPlatforms={tradingPlatforms}
								swapTypes={swapTypes}
								formState={
									formState.find((state) => state.id === form.id) ?? {
										success: undefined,
										error: undefined,
									}
								}
								reviewData={(() => {
									if (!componentState.updateDefault) return null;
									const matchingData = reviewData.filter(
										(data) => data.id === form.id
									);

									if (matchingData.length === 0) return null;
									return {
										...matchingData[0],
										tradingPlatform: Array.from(
											new Set(matchingData.map((d) => d.tradingPlatform))
										).join(","),
									};
								})()}
							/>
							{componentState.forms.length > 1 && (
								<Button
									variant="ghost"
									type="button"
									onClick={() => deleteForm(form.id)}
									className="self-end text-destructive hover:text-destructive/90"
								>
									Delete
								</Button>
							)}
						</div>
					))}
					<div className="flex gap-4 justify-end">
						<Button variant="outline" type="button" onClick={() => addForm()}>
							Add Another Form
						</Button>
						<SimpleButton type="submit" isLoading={pending}>
							Continue
						</SimpleButton>
					</div>
				</form>
			)}
			{componentState.isReviewing && (
				<div className="flex flex-col gap-6 bg-muted/50 p-6 rounded-lg">
					{reviewData && <SwapUpdateReview reviewData={reviewData} />}
					<div className="flex gap-4 justify-end mt-4">
						<Button
							variant="outline"
							onClick={() => dispatch({ type: "BACK_TO_EDIT" })}
						>
							Back to Edit
						</Button>
						<TransitionButton onClick={handleSubmit}>Submit</TransitionButton>
					</div>
				</div>
			)}
			{componentState.isSubmitted && (
				<div className="flex flex-col gap-6 bg-muted/50 p-6 rounded-lg">
					<SwapUpdateStatus formData={reviewData}></SwapUpdateStatus>
				</div>
			)}
		</div>
	);
};
