import { TableCell } from "@/components/ui/table";
import { ArrowPathIcon } from "@heroicons/react/24/outline";

export const MetricsTableCell = ({
	value,
	index,
	isPercentage = false,
	isLoading = false,
}: {
	value: number | string | null;
	index: number;
	isPercentage?: boolean;
	isLoading?: boolean;
}) => {
	let display;
	if (value == null) {
		display = "-";
	} else {
		switch (typeof value) {
			case "number":
				display = value.toLocaleString(undefined, {
					minimumFractionDigits: 2,
					maximumFractionDigits: 2,
				});
				break;
			default:
				display = value;
		}
	}

	return (
		<TableCell
			className={`text-right py-3 group-hover:bg-slate-100 ${
				index % 2 === 0 ? "bg-white" : "bg-slate-50"
			}`}
		>
			{isLoading ? (
				<div className="flex items-center justify-end">
					<ArrowPathIcon className="animate-spin h-5 w-5 mr-2" />
				</div>
			) : isPercentage && typeof value == "number" ? (
				`${display}%`
			) : (
				display
			)}
		</TableCell>
	);
};
