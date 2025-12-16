"use client";

import { SwapFormData, SwapFormState } from "@/actions/trading-symbol-actions";
import { SelectMenu, SelectMenuItem } from "@/components/SelectMenu";
import { SelectMultiple } from "@/components/SelectMultiple";
import { SelectSearch } from "@/components/SelectSearch";
import { SimpleInput } from "@/components/SimpleInput";
import { DatePickerWrapper } from "@/components/ui/date-picker-wrapper";
import { Label } from "@/components/ui/label";
import { TradingSymbolResponse } from "@/types/trading-symbol-types";

export const SwapUpdateForm = ({
	id,
	tradingSymbols,
	tradingPlatforms,
	swapTypes,
	formState,
	reviewData,
}: {
	id: string;
	tradingSymbols: TradingSymbolResponse[];
	tradingPlatforms: string[];
	swapTypes: string[];
	formState: SwapFormState;
	reviewData?: SwapFormData | null;
}) => {
	return (
		<>
			<div className="flex flex-col gap-1">
				<Label>Trading Symbol</Label>
				<SelectSearch
					name={`${id}-tradingSymbol`}
					items={tradingSymbols
						.map((item) => item.name.split(".")[0])
						.filter((name, index, array) => array.indexOf(name) === index)
						.map((name) => ({
							key: name,
							value: name,
						}))}
					defaultValue={reviewData?.tradingSymbol}
					errorMessage={formState.error?.tradingSymbol}
				/>
			</div>

			<div className="grid grid-cols-2 gap-x-4">
				<div className="flex flex-col gap-1">
					<Label>Trading Platform</Label>
					<SelectMultiple
						key="tradingPlatform"
						name={`${id}-tradingPlatform`}
						items={tradingPlatforms.map((item) => ({ key: item, value: item }))}
						defaultValue={
							reviewData &&
							reviewData.tradingPlatform &&
							reviewData.tradingPlatform.length > 0
								? reviewData.tradingPlatform.split(",").map((platform) => ({
										key: platform.trim(),
										value: platform.trim(),
								  }))
								: undefined
						}
						errorMessage={formState.error?.tradingPlatform}
					/>
				</div>
				<div className="flex flex-col gap-1">
					<Label>Type</Label>
					<SelectMenu
						key="swapType"
						name={`${id}-swapType`}
						items={swapTypes.map(
							(item) => ({ key: item, value: item } as SelectMenuItem)
						)}
						defaultValue={reviewData?.swapType}
						errorMessage={formState.error?.swapType}
					/>
				</div>
			</div>
			<div className="grid grid-cols-2 gap-x-4">
				<div className="flex flex-col gap-1">
					<Label>Short Rate</Label>
					<SimpleInput
						type="number"
						placeholder="Enter short rate"
						name={`${id}-askRate`}
						id="askRate"
						step="0.00001"
						defaultValue={reviewData?.askRate}
						errorMessage={formState.error?.askRate}
					/>
				</div>
				<div className="flex flex-col gap-1">
					<Label>Long Rate</Label>
					<SimpleInput
						type="number"
						placeholder="Enter long rate"
						name={`${id}-bidRate`}
						id="bidRate"
						step="0.00001"
						defaultValue={reviewData?.bidRate}
						errorMessage={formState.error?.bidRate}
					/>
				</div>
			</div>
			<div className="flex flex-col gap-1">
				<Label>Date</Label>
				<DatePickerWrapper
					dateInput={reviewData?.date ?? new Date().toLocaleDateString("en-US")}
					name={`${id}-date`}
				/>
			</div>
		</>
	);
};
