import {NextResponse} from 'next/server'
import type {NextRequest} from 'next/server'
import {getSessionCookie} from "better-auth/cookies";

// This function can be marked `async` if using `await` inside
export function proxy(request: NextRequest) {
    const sessionCookie = getSessionCookie(request);

    if (!sessionCookie) {
        const signinUrl = new URL("/auth/sign-in", request.url);
        signinUrl.searchParams.set("callbackUrl", request.nextUrl.pathname + request.nextUrl.search);
        return NextResponse.redirect(signinUrl);
    }

    return NextResponse.next();
}

export const config = {
    matcher: ["/session"],
}