"use client";

import {
	buildSessions,
	SessionFormData,
	SessionFormState,
	validateSessions,
} from "@/actions/trading-symbol-actions";
import { SimpleButton } from "@/components/SimpleButton";
import { TransitionButton } from "@/components/TransitionButton";
import { Button } from "@/components/ui/button";
import { sessionsComponentReducer } from "@/reducers/sessions-reducer";
import { TradingSymbolResponse } from "@/types/trading-symbol-types";
import { useEffect, useReducer, useTransition } from "react";
import { useFormState } from "react-dom";
import { SessionsForm } from "./SessionsForm";
import { SessionsReview } from "./SessionsReview";
import { SessionsStatus } from "./SessionsStatus";

export const SessionsComponent = ({
	tradingSymbols,
}: {
	tradingSymbols: TradingSymbolResponse[];
}) => {
	const [componentState, dispatch] = useReducer(sessionsComponentReducer, {
		isSubmitted: false,
		isReviewing: false,
		updateDefault: false,
		currentForm: null,
		forms: [{ id: Date.now() }],
	});

	const [pending, startTransition] = useTransition();
	const [formState, validateAction] = useFormState<
		SessionFormState[],
		FormData
	>(validateSessions, [{ success: undefined, error: undefined }]);

	const [reviewData, buildSessionsAction] = useFormState<
		SessionFormData[],
		FormData
	>(buildSessions.bind(null, tradingSymbols), []);

	const handleReview = (e: React.FormEvent<HTMLFormElement>) => {
		e.preventDefault();
		const formData = new FormData(e.currentTarget);
		dispatch({ type: "SAVE_FORM_STATE", payload: formData });

		startTransition(() => {
			validateAction(formData);
		});
	};

	const handleSubmit = () => {
		dispatch({ type: "SUBMIT" });
	};

	useEffect(() => {
		const form = componentState.currentForm;
		if (formState.length > 0 && form) {
			const isValidForReview = formState.every(
				(state) => state.success === true
			);

			if (isValidForReview) {
				startTransition(() => {
					buildSessionsAction(form);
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
							<SessionsForm
								id={`${form.id}`}
								tradingSymbols={tradingSymbols}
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
													.filter((symbol) => !symbol?.includes("."))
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
					{reviewData && <SessionsReview reviewData={reviewData} />}
					<div className="flex gap-4 justify-end mt-4">
						<Button
							variant="outline"
							onClick={() => {
								dispatch({ type: "BACK_TO_EDIT" });
							}}
						>
							Back to Edit
						</Button>
						<TransitionButton onClick={handleSubmit}>Submit</TransitionButton>
					</div>
				</div>
			)}

			{componentState.isSubmitted && (
				<div className="flex flex-col gap-6 bg-muted/50 p-6 rounded-lg">
					<SessionsStatus formData={reviewData}></SessionsStatus>
				</div>
			)}
		</div>
	);
};
