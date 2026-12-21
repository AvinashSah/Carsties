"use client"

import {
    CarFrontIcon,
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
import {useRouter} from "next/navigation";
import {authClient} from "@/lib/auth-client";

type Props = {
    user: User
}

export function UserMenu({user}: Props) {
    const router = useRouter();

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
            <DropdownMenuTrigger render={<Button variant="outline">{user.name}</Button>}/>
            <DropdownMenuContent>
                <DropdownMenuItem>
                    <UserIcon/>
                    My Auctions
                </DropdownMenuItem>
                <DropdownMenuItem>
                    <TrophyIcon/>
                    Auctions Won
                </DropdownMenuItem>
                <DropdownMenuItem>
                    <CarFrontIcon/>
                    Sell my Car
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
