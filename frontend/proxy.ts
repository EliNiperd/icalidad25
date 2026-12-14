import NextAuth from "next-auth";
import { NextResponse } from "next/server";
import { authConfig } from "./auth.config";

const { auth } = NextAuth(authConfig);

export const SESSION_COOKIE_NAMES = [
  "authjs.session-token",
  "__Secure-authjs.session-token",
  "next-auth.session-token",
  "__Secure-next-auth.session-token",
] as const;

function clearStaleSessionCookies(response: NextResponse): NextResponse {
  for (const name of SESSION_COOKIE_NAMES) {
    response.cookies.delete(name);
  }
  return response;
}

export const proxy = auth((req) => {
  const { nextUrl } = req;
  const isLoggedIn = Boolean(req.auth?.user?.id);
  const isProtectedRoute = nextUrl.pathname.startsWith("/icalidad");
  const isLoginRoute = nextUrl.pathname === "/login";
  const hasStaleSessionCookie = SESSION_COOKIE_NAMES.some((name) =>
    req.cookies.has(name)
  );

  if (isProtectedRoute && !isLoggedIn) {
    const loginUrl = new URL("/login", nextUrl);
    const callbackPath = `${nextUrl.pathname}${nextUrl.search}`;
    if (callbackPath && callbackPath !== "/login") {
      loginUrl.searchParams.set("callbackUrl", callbackPath);
    }
    const response = NextResponse.redirect(loginUrl);
    return hasStaleSessionCookie ? clearStaleSessionCookies(response) : response;
  }

  if (isLoginRoute) {
    if (isLoggedIn) {
      return NextResponse.redirect(new URL("/icalidad/dashboard", nextUrl));
    }
    if (hasStaleSessionCookie) {
      return clearStaleSessionCookies(NextResponse.next());
    }
  }

  return NextResponse.next();
});

export default proxy;

export const config = {
  matcher: ["/icalidad/:path*", "/login"],
};
