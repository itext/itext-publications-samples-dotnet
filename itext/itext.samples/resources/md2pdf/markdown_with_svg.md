# Markdown with SVG

## An SVG image

The following image is loaded relative to the configured base URI.

![A workflow from Markdown to PDF](workflow.svg)

## Inline SVG

<svg xmlns="http://www.w3.org/2000/svg" width="240" height="80" viewBox="0 0 240 80">
  <rect x="5" y="5" width="230" height="70" rx="12" fill="#ebf3f7" stroke="#005a82" />
  <circle cx="45" cy="40" r="22" fill="#005a82" />
  <path d="M33 40 L42 49 L58 30" fill="none" stroke="white" stroke-width="4" />
  <text x="85" y="47" font-family="sans-serif" font-size="20" fill="#005a82">SVG in PDF</text>
</svg>
