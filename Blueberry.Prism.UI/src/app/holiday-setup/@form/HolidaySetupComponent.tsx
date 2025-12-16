"use client";

import * as React from "react";
import {
	buildHolidaySetup,
	HolidaySetupFormData,
	HolidaySetupFormState,
	validateHolidaySetup,
} from "@/actions/trading-symbol-actions";
import { SimpleButton } from "@/components/SimpleButton";
import { TransitionButton } from "@/components/TransitionButton";
import { Button } from "@/components/ui/button";
import { holidaySetupComponentReducer } from "@/reducers/holiday-setup-reducer";
import {
	TradingSymbolResponse,
	TradingSymbolSecurityResponse,
} from "@/types/trading-symbol-types";
import { useEffect, useReducer, useTransition } from "react";
import { useFormState } from "react-dom";
import { HolidaySetupForm } from "./HolidaySetupForm";
import { HolidaySetupReview } from "./HolidaySetupReview";
import { HolidaySetupStatus } from "./HolidaySetupStatus";

export const HolidaySetupComponent = ({
	tradingSymbols,
	securities,
}: {
	tradingSymbols: TradingSymbolResponse[];
	securities: TradingSymbolSecurityResponse[];
}) => {
	const [componentState, dispatch] = useReducer(holidaySetupComponentReducer, {
		isSubmitted: false,
		isReviewing: false,
		updateDefault: false,
		currentForm: null,
		forms: [{ id: Date.now() }],
		tradingSymbols: tradingSymbols,
		securities: securities,
	});
	const [pending, startTransition] = useTransition();
	const [formState, validateAction] = useFormState<
		HolidaySetupFormState[],
		FormData
	>(validateHolidaySetup, [{ success: undefined, error: undefined }]);

	const [reviewData, buildHolidaySetupAction] = useFormState<
		HolidaySetupFormData[],
		FormData
	>(
		buildHolidaySetup.bind(
			null,
			componentState.tradingSymbols,
			componentState.securities
		),
		[]
	);

	const handleReview = (e: React.FormEvent<HTMLFormElement>) => {
		e.preventDefault();
		const formData = new FormData(e.currentTarget);
		dispatch({
			type: "SAVE_FORM_STATE",
			payload: formData,
			tradingSymbols: tradingSymbols,
			securities: securities,
		});

		startTransition(() => {
			validateAction(formData);
		});
	};

	const handleSubmit = () => {
		dispatch({ type: "SUBMIT" });
	};

	useEffect(() => {
		if (formState.length > 0 && componentState.currentForm) {
			const isValidForReview = formState.every(
				(state) => state.success === true
			);

			if (isValidForReview) {
				startTransition(() => {
					buildHolidaySetupAction(componentState.currentForm!);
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
							<HolidaySetupForm
								id={`${form.id}`}
								tradingSymbols={tradingSymbols}
								securities={securities}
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
										tradingSymbol: Array.from(
											new Set(
												matchingData
													.map((d) => d.tradingSymbol)
													.filter((symbol) => symbol && !symbol?.includes("."))
											)
										).join(","),
										security: Array.from(
											new Set(
												matchingData
													.map((d) => d.security)
													.filter((security) => !!security)
											)
										).join(","),
									};
								})()}
							/>
						</div>
					))}
					<div className="flex gap-4 justify-end">
						<SimpleButton type="submit" isLoading={pending}>
							Continue
						</SimpleButton>
					</div>
				</form>
			)}
			{componentState.isReviewing && (
				<div className="flex flex-col gap-6 bg-muted/50 p-6 rounded-lg">
					{reviewData && <HolidaySetupReview reviewData={reviewData} />}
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
					<HolidaySetupStatus formData={reviewData}></HolidaySetupStatus>
				</div>
			)}
		</div>
	);
};
