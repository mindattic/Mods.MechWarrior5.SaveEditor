/** The address when it is a page of Sarna.net, as SarnaLink.Open checks; nothing else is ever opened. */
export function sarnaPage(address: string | null | undefined): string | undefined {
  const url = address ? URL.parse(address) : null;
  return url?.protocol === "https:" && url.host === "www.sarna.net" ? url.href : undefined;
}
