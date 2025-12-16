import { Skeleton } from "@/components/ui/skeleton";

export default function Loading() {
	return (
		<>
			<div className="flex flex-1">
				<Skeleton className="h-[80vh] w-full" />
			</div>
		</>
	);
}
