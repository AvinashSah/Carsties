import {betterAuth} from "better-auth";
import {genericOAuth, username} from "better-auth/plugins";
import {headers} from "next/headers";

export const auth = betterAuth({
    user: {
        additionalFields: {
            username: {
                type: "string",
                required: true,
            }
        }
    },
    plugins: [
        genericOAuth({
            config: [
                {
                    providerId: "duende",
                    clientId: "nextApp",
                    clientSecret: "NotASecret",
                    discoveryUrl: process.env.ID_URL_INTERNAL + '/.well-known/openid-configuration',
                    authorizationUrl: process.env.NEXT_PUBLIC_ID_URL + "/connect/authorize",
                    tokenUrl: process.env.ID_URL_INTERNAL + "/connect/token",
                    userInfoUrl: process.env.ID_URL_INTERNAL + "/connect/userinfo",
                    // opened by the browser, so it must be the public URL, not the docker-internal one from discovery
                    endSessionEndpoint: process.env.NEXT_PUBLIC_ID_URL + "/connect/endsession",
                    scopes: ["openid", "profile", "auctionApp"],
                    pkce: true,
                    mapProfileToUser: (profile) => ({
                        username:
                            typeof profile.username === "string" ? profile.username : undefined,
                    }),
                    prompt: 'login'
                }
            ]
        }),
        username()
    ]
});

export async function getCurrentUser() {
    // Outside the try: Next.js interrupts headers() during prerendering, and that must not be caught
    const requestHeaders = await headers();

    try {
        const session = await auth.api.getSession({
            headers: requestHeaders
        });

        if (!session) return null;

        return session.user;
    } catch (err) {
        console.log(err);
        return null;
    }
}

export type SessionUser = typeof auth.$Infer.Session.user;