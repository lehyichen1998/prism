"use client";

import {
	SessionFormData,
	SessionFormState,
} from "@/actions/trading-symbol-actions";
import { SelectMenu } from "@/components/SelectMenu";
import { SelectMultiple } from "@/components/SelectMultiple";
import { TimePicker } from "@/components/TimePicker";
import { Button } from "@/components/ui/button";
import { Label } from "@/components/ui/label";
import { sessionsFormReducer } from "@/reducers/sessions-reducer";
import { TradingSymbolResponse } from "@/types/trading-symbol-types";
import { PlusIcon, TrashIcon } from "@heroicons/react/20/solid";
import { useEffect, useReducer } from "react";

const days = [
	"Sunday",
	"Monday",
	"Tuesday",
	"Wednesday",
	"Thursday",
	"Friday",
	"Saturday",
];

export const SessionsForm = ({
	id,
	tradingSymbols,
	formState,
	reviewData,
}: {
	id: string;
	tradingSymbols: TradingSymbolResponse[];
	formState: SessionFormState;
	reviewData?: SessionFormData | null;
}) => {
	const [state, dispatch] = useReducer(sessionsFormReducer, {
		sessions: [],
	});

	useEffect(() => {
		if (!reviewData) return;

		dispatch({
			type: "INIT_SESSION",
			payload: Array.from({ length: reviewData.quoteSessions.length }).map(
				(_, index) => ({
					id: Date.now() + index,
					day: reviewData.quoteSessions[index].dayofWeek,
					quotes: reviewData.quoteSessions[index].sessions,
					trades: reviewData.tradeSessions[index].sessions,
				})
			),
		});
	}, [reviewData]);

	return (
		<>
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

			<div className="grid gap-x-4">
				<div className="flex flex-col gap-1">
					<div className="grid">
						<div className="flex items-center gap-2">
							<Label>Sessions</Label>
							<Button
								type="button"
								variant="outline"
								className="w-[10px] h-[30px]"
								onClick={() =>
									dispatch({
										type: "ADD_SESSION",
									})
								}
							>
								<PlusIcon className="w-2 h-2" />
							</Button>
						</div>
						{formState.error?.sessions && (
							<p className="text-destructive text-sm pt-1">
								{formState.error.sessions}
							</p>
						)}
					</div>

					{state.sessions.map((session) => (
						<div key={session.id}>
							<div className="flex gap-2">
								<div className="w-1/2">
									<SelectMenu
										name={`${id}-sessions-${session.id}-day`}
										defaultValue={
											session.day != undefined ? days[session.day] : undefined
										}
										items={days
											.filter(
												(day) =>
													!state.sessions.some(
														(s) =>
															s.day === days.indexOf(day) && s.id !== session.id
													)
											)
											.map((day) => ({
												key: day,
												value: day,
											}))}
										onChange={(value) => {
											dispatch({
												type: "UPDATE_SESSION",
												payload: {
													id: session.id,
													session: { ...session, day: days.indexOf(value) },
												},
											});
										}}
										errorMessage={
											formState.error?.quoteTradeSessions?.find(
												(q) => q.key === `${id}-sessions-${session.id}`
											)?.error
										}
									/>
								</div>

								{state.sessions.length > 1 && (
									<Button
										type="button"
										variant="outline"
										className="w-fit h-9 mt-2 text-primary"
										onClick={() => {
											dispatch({
												type: "DELETE_SESSION",
												payload: { id: session.id },
											});
										}}
									>
										<TrashIcon className="w-2 h-2" />
									</Button>
								)}
								{session.day !== undefined &&
									session.quotes?.length > 0 &&
									session.quotes?.length < 3 && (
										<Button
											type="button"
											variant="outline"
											className="w-fit h-9 mt-2"
											onClick={() => {
												dispatch({
													type: "ADD_SESSION_QUOTE_TRADE",
													payload: {
														id: session.id,
													},
												});
											}}
										>
											<PlusIcon className="w-2 h-2" /> Add Hours
										</Button>
									)}
							</div>

							{session.day !== undefined && (
								<div className="mt-2 grid grid-cols-5 gap-y-2 items-end">
									{Array.from({ length: session.quotes?.length ?? 0 }).map(
										(_, quoteIndex) => (
											<>
												<TimePicker
													name={`${id}-quotes-${session.id}-${quoteIndex}-day-${session.day}-open`}
													date={(() => {
														const date = new Date();
														date.setHours(
															session.quotes[quoteIndex].openHour,
															session.quotes[quoteIndex].openMin
														);
														return date;
													})()}
													setDate={(date) => {
														if (!date) return;

														dispatch({
															type: "UPDATE_SESSION_QUOTE",
															payload: {
																id: session.id,
																quoteIndex,
																field: "open",
																date,
															},
														});
													}}
													customLabel="Market Hours (Open)"
												/>
												<TimePicker
													name={`${id}-quotes-${session.id}-${quoteIndex}-day-${session.day}-close`}
													date={(() => {
														const date = new Date();
														date.setHours(
															session.quotes[quoteIndex].closeHour,
															session.quotes[quoteIndex].closeMin
														);
														return date;
													})()}
													setDate={(date) => {
														if (!date) return;

														dispatch({
															type: "UPDATE_SESSION_QUOTE",
															payload: {
																id: session.id,
																quoteIndex,
																field: "close",
																date,
															},
														});
													}}
													customLabel="Market Hours (Close)"
												/>
												<TimePicker
													name={`${id}-trades-${session.id}-${quoteIndex}-day-${session.day}-open`}
													date={(() => {
														const date = new Date();
														date.setHours(
															session.trades[quoteIndex].openHour,
															session.trades[quoteIndex].openMin
														);
														return date;
													})()}
													setDate={(date) => {
														if (!date) return;

														dispatch({
															type: "UPDATE_SESSION_TRADE",
															payload: {
																id: session.id,
																tradeIndex: quoteIndex,
																field: "open",
																date,
															},
														});
													}}
													customLabel="Trading Hours (Open)"
												/>
												<TimePicker
													name={`${id}-trades-${session.id}-${quoteIndex}-day-${session.day}-close`}
													date={(() => {
														const date = new Date();
														date.setHours(
															session.trades[quoteIndex].closeHour,
															session.trades[quoteIndex].closeMin
														);
														return date;
													})()}
													setDate={(date) => {
														if (!date) return;

														dispatch({
															type: "UPDATE_SESSION_TRADE",
															payload: {
																id: session.id,
																tradeIndex: quoteIndex,
																field: "close",
																date,
															},
														});
													}}
													customLabel="Trading Hours (Close)"
												/>
												{session.quotes?.length > 1 && (
													<Button
														type="button"
														variant="outline"
														className="w-fit h-9 mt-2 text-primary"
														onClick={() => {
															dispatch({
																type: "DELETE_SESSION_QUOTE_TRADE",
																payload: {
																	id: session.id,
																	quoteIndex,
																},
															});
														}}
													>
														<TrashIcon className="w-2 h-2" />
													</Button>
												)}
											</>
										)
									)}
								</div>
							)}
						</div>
					))}
				</div>
			</div>
		</>
	);
};
