"use client"

import {
    CarFrontIcon, ChevronDown,
    CreditCardIcon,
    LogOutIcon,
    SettingsIcon, TrophyIcon,
    UserIcon,
} from "lucide-react"

import {Button} from "@/components/ui/button"
import {
    DropdownMenu,
    DropdownMenuContent,
    DropdownMenuItem,
    DropdownMenuSeparator,
    DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu"
import {User} from "better-auth";
import Link from "next/link";
import {usePathname, useRouter, useSearchParams} from "next/navigation";
import {authClient} from "@/lib/auth-client";
import {SessionUser} from "@/lib/auth";

type Props = {
    user: SessionUser
}

export function UserMenu({user}: Props) {
    const router = useRouter();
    const pathName = usePathname();
    const searchParams = useSearchParams();

    const setParams = (key: 'seller' | 'winner', value: string) => {
        const params = new URLSearchParams(searchParams);

        if (key === "seller" && params.has('winner')) params.delete('winner');
        if (key === "winner" && params.has('seller')) params.delete('seller');

        params.set(key, value);
        params.set('pageNumber', '1');

        const dest = pathName === '/' ? pathName : '/';

        router.push(`${dest}?${params.toString()}`);
    }

    const signOut = () => {
        void authClient.signOut({
            // where the identity server sends the user back to after logging out
            callbackURL: "/",
            fetchOptions: {
                onSuccess: ({data}) => {
                    // better-auth is already redirecting to the identity server
                    if (data?.redirect) return;
                    router.push("/");
                    router.refresh();
                }
            }
        })
    }

    return (
        <DropdownMenu>
            <DropdownMenuTrigger render={<Button variant="outline">{user.name} <ChevronDown/> </Button>}/>
            <DropdownMenuContent>
                <DropdownMenuItem onClick={() => setParams('seller', user.username)}>
                    <UserIcon/>
                    My Auctions
                </DropdownMenuItem>
                <DropdownMenuItem onClick={() => setParams('winner', user.username)}>
                    <TrophyIcon/>
                    Auctions Won
                </DropdownMenuItem>
                <DropdownMenuItem>
                    <Link href='/listings/create' className='flex gap-2 items-center'>
                        <CarFrontIcon/>
                        Sell my Car
                    </Link>

                </DropdownMenuItem>
                <DropdownMenuItem>
                    <Link href="/session" className='flex gap-2 items-center'>
                        <SettingsIcon/>
                        Session
                    </Link>
                </DropdownMenuItem>
                <DropdownMenuSeparator/>
                <DropdownMenuItem variant="destructive" onClick={signOut}>
                    <LogOutIcon/>
                    Log out
                </DropdownMenuItem>
            </DropdownMenuContent>
        </DropdownMenu>
    )
}
