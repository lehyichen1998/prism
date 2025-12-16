import { ExceptionCode } from "@/types/enums/exceptionCode";
import { redirect } from "next/navigation";

export const handleApiError = (error: string, currentPath: string) => {
	switch (error) {
		case ExceptionCode.ERROR_403:
			redirect(
				`/error/unauthorized?redirectTo=${encodeURIComponent(currentPath)}`
			);
		case ExceptionCode.ERROR_504:
			redirect(
				`/error/server-timeout?redirectTo=${encodeURIComponent(currentPath)}`
			);

		default:
			throw new Error(`API Error: ${error}`);
	}
};
