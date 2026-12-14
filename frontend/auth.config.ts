import type { NextAuthConfig } from "next-auth";
import { isSessionTokenExpired } from "@/lib/utils/jwt";

export const authConfig = {
  trustHost: true,
  useSecureCookies: (process.env.AUTH_URL || process.env.NEXTAUTH_URL || "").startsWith(
    "https://"
  ),
  session: {
    strategy: "jwt",
    maxAge: 30 * 24 * 60 * 60, // 30 días máximo (controlado por customExp según Recordarme)
  },
  providers: [],
  pages: {
    signIn: "/login",
  },
  callbacks: {
    jwt({ token, user }) {
      if (user) {
        const rememberMe = Boolean((user as any).rememberMe);
        const ttlSeconds = rememberMe ? 30 * 24 * 60 * 60 : 8 * 60 * 60;
        token.customExp = Math.floor(Date.now() / 1000) + ttlSeconds;
        token.id = user.id ?? token.id ?? "";
        token.username = (user as any).username ?? token.username ?? "";
        token.roles = (user as any).roles ?? token.roles ?? [];
        token.token = (user as any).token ?? token.token ?? "";
        token.nombreRol = (user as any).nombreRol ?? token.nombreRol ?? "";
        token.idRol = (user as any).idRol ?? token.idRol ?? 0;
      }

      if (isSessionTokenExpired(token)) {
        return null;
      }

      return token;
    },
    session({ session, token }) {
      if (!token) return session;
      session.user.id = (token.id as string) ?? "";
      session.user.username = (token.username as string) ?? "";
      session.user.roles = (token.roles as string[]) ?? [];
      session.user.token = (token.token as string) ?? "";
      session.user.nombreRol = (token.nombreRol as string) ?? "";
      session.user.idRol = (token.idRol as number) ?? 0;
      return session;
    },
    authorized({ auth, request: { nextUrl } }) {
      const isLoggedIn = Boolean(auth?.user?.id);
      const isProtectedRoute = nextUrl.pathname.startsWith("/icalidad");

      if (isProtectedRoute) {
        if (isLoggedIn) return true;
        return false; // NextAuth redirige automáticamente a /login?callbackUrl=...
      }

      if (isLoggedIn && nextUrl.pathname === "/login") {
        return Response.redirect(new URL("/icalidad/dashboard", nextUrl));
      }

      return true;
    },
  },
} satisfies NextAuthConfig;
