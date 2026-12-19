"""Read public design-system guidance; preserve source text for this review."""

from concurrent.futures import ThreadPoolExecutor
from datetime import datetime, timezone
from html.parser import HTMLParser
import json
from pathlib import Path
from urllib.request import Request, urlopen


class TextReader(HTMLParser):
    def __init__(self):
        super().__init__()
        self.skip = 0
        self.parts = []

    def handle_starttag(self, tag, attrs):
        if tag in ("script", "style", "noscript"):
            self.skip += 1

    def handle_endtag(self, tag):
        if tag in ("script", "style", "noscript") and self.skip:
            self.skip -= 1

    def handle_data(self, data):
        if not self.skip and data.strip():
            self.parts.append(" ".join(data.split()))


SOURCES = [
    ("carbon-header", "https://carbondesignsystem.com/components/UI-shell-header/usage/"),
    ("carbon-data-table", "https://carbondesignsystem.com/components/data-table/usage/"),
    ("govuk-service-navigation", "https://design-system.service.gov.uk/components/service-navigation/"),
    ("govuk-tabs", "https://design-system.service.gov.uk/components/tabs/"),
    ("uswds-header", "https://designsystem.digital.gov/components/header/"),
]


def read_source(source):
    name, url = source
    try:
        request = Request(url, headers={"User-Agent": "Mozilla/5.0 (design research)"})
        with urlopen(request, timeout=30) as response:
            html = response.read().decode("utf-8", errors="replace")
            final_url, status = response.url, response.status
        reader = TextReader()
        reader.feed(html)
        return {"name": name, "url": url, "final_url": final_url, "status": status,
                "text": "\n".join(reader.parts)}
    except Exception as error:
        return {"name": name, "url": url, "error": str(error)}


if __name__ == "__main__":
    root = Path(__file__).parent
    with ThreadPoolExecutor(max_workers=5) as pool:
        sources = list(pool.map(read_source, SOURCES))
    result = {"retrieved_at": datetime.now(timezone.utc).isoformat(), "sources": sources}
    (root / "web-sources.json").write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding="utf-8")
    for source in sources:
        print(json.dumps({key: value for key, value in source.items() if key != "text"}, ensure_ascii=True))
        lines = source.get("text", "").splitlines()
        selected = set()
        for index, line in enumerate(lines):
            if any(term in line.lower() for term in (
                "when to use", "when not", "fewer", "number of", "navigation items", "navigation links",
                "row actions", "multiple pages", "separate pages", "user research", "primary navigation",
                "organise", "organize", "hierarchy", "limited", "hidden", "tabs are", "tabs can",
            )):
                selected.update(range(max(0, index - 1), min(len(lines), index + 4)))
        print("\n".join(lines[index] for index in sorted(selected))[:9500])
