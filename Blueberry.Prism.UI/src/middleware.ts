import {
	getAccessToken,
	withMiddlewareAuthRequired,
} from "@auth0/nextjs-auth0/edge";
import { NextResponse } from "next/server";

export const config = {
	matcher: ["/((?!api/health|_next/static|_next/image|favicon.ico).*)"],
};

export default withMiddlewareAuthRequired({
	returnTo(req) {
		return `${req.nextUrl.basePath}${req.nextUrl.pathname}${req.nextUrl.search}${req.nextUrl.hash}`;
	},

	async middleware(req) {
		const res = NextResponse.next();

		try {
			await getAccessToken(req, res);
		} catch (e) {
			const { code } = e as { code: string };
			if (code == "ERR_EXPIRED_ACCESS_TOKEN") {
				return NextResponse.redirect(new URL("/api/auth/login", req.url));
			}

			throw e;
		}

		return res;
	},
});
