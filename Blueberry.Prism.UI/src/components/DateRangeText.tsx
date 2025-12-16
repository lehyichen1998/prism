import { DateRange } from "react-day-picker";

function DateRangeText({ range }: { range: DateRange }) {
	const timeString =
		(range.from ?? new Date()).toLocaleDateString("en-US", {
			day: "2-digit",
			month: "short",
			year: "numeric",
		}) +
		" - " +
		(range.to ?? new Date()).toLocaleDateString("en-US", {
			day: "2-digit",
			month: "short",
			year: "numeric",
		});

	return <span>{timeString}</span>;
}

export default DateRangeText;
