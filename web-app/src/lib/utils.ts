import {format} from "date-fns";

export {cn} from "cn"

// Order must match the BidStatus enum in BidService
const bidStatuses = ['Accepted', 'AcceptedBelowReserve', 'TooLow', 'Finished'];

export function toBidStatusName(status: string) {
    return bidStatuses[Number(status)] ?? status;
}
export const inrFormatter = new Intl.NumberFormat('en-IN', {
    style: "currency",
    currency: "INR"
});

export function toDateTimeLocal(date: string) {
    return format(new Date(date), "yyyy-MM-dd'T'HH:mm")
}

export function formatDateTime(date: string) {
    return format(date, "dd MM yyy h:mm:ss a")
}

export function splitPascalCase(value:string){
    return value.replace(/([a-z])([A-Z])/g,'$1 $2');
}

export function debounce<F extends (...args: Parameters<F>) => ReturnType<F>>(
    func: F,
    waitFor: number,) {
    let timeout: ReturnType<typeof setTimeout>;

    const debounced = (...args: Parameters<F>): void => {
        clearTimeout(timeout);
        timeout = setTimeout(() => func(...args), waitFor);
    };
    debounced.cancel = () => clearTimeout(timeout);
    return debounced;
}