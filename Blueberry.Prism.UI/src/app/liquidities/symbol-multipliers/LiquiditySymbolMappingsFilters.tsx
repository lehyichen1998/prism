"use client";

import { SimpleButton } from "@/components/SimpleButton";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Filters } from "@/types/pagination";

export const LiquiditySymbolMultipliersFilters = ({
	filters,
	handleFilterChange,
	canCreate,
	isPending,
}: {
	filters: Filters;
	handleFilterChange: (newFilters: Filters) => void;
	canCreate: boolean;
	isPending: boolean;
}) => {
	const localFilters = { ...filters };

	const applyFilters = () => {
		handleFilterChange(localFilters);
	};

	return (
		<div className="pl-1">
			<div className="w-full">
				<div className="grid grid-cols-2">
					<div className="grid grid-cols-3 gap-4">
						<div className="flex flex-col gap-2">
							<Label>Symbol Name</Label>
							<Input
								name="query"
								onChange={(e) => {
									localFilters.query = e.target.value;
								}}
								onKeyDown={(e) => {
									if (e.key === "Enter") {
										applyFilters();
									}
								}}
								defaultValue={filters.query}
							/>
						</div>
						<div className="flex flex-col justify-end">
							<SimpleButton
								isLoading={isPending}
								className="h-9 w-fit px-4 bg-primary text-primary-foreground hover:bg-primary/90 rounded-md"
								onClick={applyFilters}
							>
								Apply Filters
							</SimpleButton>
						</div>
					</div>
				</div>
			</div>
		</div>
	);
};
