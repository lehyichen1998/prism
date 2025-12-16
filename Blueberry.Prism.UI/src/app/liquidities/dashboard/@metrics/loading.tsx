import { Skeleton } from "@/components/ui/skeleton";

export default async function Loading() {
	return (
		<>
			<Skeleton className="h-[40vh] w-full" />
		</>
	);
}
