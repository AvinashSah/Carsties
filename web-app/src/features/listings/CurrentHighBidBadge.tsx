import {clsx} from "cn";
import {Badge} from "@/components/ui/badge";
import {inrFormatter} from "@/lib/utils";

type Props = {
    amount?: number;
    reservePrice: number;
}

export default function CurrentHighBidBadge({amount, reservePrice}: Props) {
    const text = amount ? `${inrFormatter.format(amount)}` : 'No bids';

    return (
        <Badge className={clsx('border-2 border-white text-white py-1 px-2 rounded-lg', {
            'bg-green-600': amount && amount >= reservePrice,
            'bg-amber-600': amount && amount < reservePrice,
            'bg-red-600': !amount
        })}>
            {text}
        </Badge>
    );
}