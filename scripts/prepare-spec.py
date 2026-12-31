#!/usr/bin/env python3
"""Make Treg's published OpenAPI document usable for a client.

The document is the raw FastAPI output: it has no server, no security scheme and no tags, repeats the
credential as a parameter of every operation, and types almost every answer as a free-form object.
The answer schemas added here describe the live answers and https://github.com/superdesigndev/treg.
"""
import json
import pathlib
import re
import sys

source, destination = map(pathlib.Path, sys.argv[1:])
spec = json.loads(source.read_text())
paths = spec['paths']
schemas = spec['components']['schemas']

# Staff, browser sign-in and installer routes: none of them is callable with an API token.
EXCLUDED = ('/admin/', '/auth/', '/cli/', '/onboard/', '/oauth/pick', '/oauth/callback')
KEPT = {'/auth/me'}
# `/call/{rest}` takes any method, query, body and header and answers in headers too, which OpenAPI cannot
# express: it is TregClient.CallAsync. `/catalog/find` streams NDJSON for the website.
HANDWRITTEN = {'/call/{rest}', '/catalog/find'}
for path in HANDWRITTEN | KEPT:
    if path not in paths:
        raise SystemExit(f'Upstream removed {path}; review the client')
for path in list(paths):
    if path in HANDWRITTEN or '/sso' in path or path.startswith(EXCLUDED) and path not in KEPT:
        del paths[path]

names = set()
for path, item in paths.items():
    for method, operation in item.items():
        suffix = re.sub(r'\W', '_', path) + '_' + method
        name = operation['operationId'].removesuffix(suffix)
        if name in names:
            raise SystemExit(f'Two operations are named {name}')
        names.add(name)
        operation['operationId'] = name
        operation['tags'] = [path.split('/')[1]]
        # The credential is the security scheme; the cookie belongs to the dashboard.
        operation['parameters'] = [p for p in operation.get('parameters', [])
                                   if p['name'] not in ('x-treg-token', 'treg_session')]

STRING = {'type': ['string', 'null']}
INTEGER = {'type': ['integer', 'null'], 'format': 'int64'}
NUMBER = {'type': ['number', 'null'], 'format': 'double'}
BOOLEAN = {'type': ['boolean', 'null']}
ANY = {}


def ref(name):
    return {'$ref': '#/components/schemas/' + name}


def array(items):
    return {'type': ['array', 'null'], 'items': items}


def add(name, description, /, **properties):
    if name in schemas:
        raise SystemExit(f'Upstream introduced {name}; review the local schema')
    schemas[name] = {'type': 'object', 'title': name, 'description': description,
                     'properties': properties, 'additionalProperties': True}


add('CatalogCost', 'What a call costs. `usd` is the price to plan with; `X-Treg-Cost-Micro` is the charge.',
    type=STRING, value=ANY, currency=STRING, unit=STRING, usd=NUMBER, usd_min=NUMBER, note=STRING,
    source=STRING, confidence=STRING, checked=STRING, varies=BOOLEAN)
add('CatalogObserved', 'What the calls Treg served to this tool say.',
    samples=INTEGER, decided=INTEGER, ok_rate=NUMBER, p50_ms=NUMBER, p95_ms=NUMBER,
    last_ok_days=NUMBER, hit_rate=NUMBER, hit_samples=INTEGER)
add('CatalogDailyFree', 'Present when the tool can be called at no cost with `:free` after its id.',
    left=INTEGER, limit=INTEGER, sponsored_by=ANY, call_max_usd=NUMBER, call_template=STRING)
add('CatalogTool', 'One callable tool of the catalog.',
    id={'type': 'string'}, provider=STRING, provider_display=STRING, name=STRING, summary=STRING,
    method=STRING, path=STRING, scope=STRING, tier=STRING, kind=STRING, domain=STRING,
    call_template=STRING, cost=ref('CatalogCost'), input=ANY, test_request=ANY, miss=ANY,
    capability=STRING, capability_description=STRING, platform=STRING, platform_label=STRING,
    routed_children=array({'type': 'string'}), platform_eligible=BOOLEAN, platform_blocked=ANY,
    status=STRING, status_note=STRING, superseded_by=STRING, verified=ANY, added=STRING, docs_url=STRING,
    score=NUMBER, observed=ref('CatalogObserved'), daily_free=ref('CatalogDailyFree'),
    **{'async': ANY})
schemas['CatalogTool']['required'] = ['id']
add('CatalogSearchAnswer', 'Tools that do the described job.',
    query=STRING, count=INTEGER, total=INTEGER, results=array(ref('CatalogTool')), hints=array({'type': 'string'}))
add('CatalogToolDetails', 'Everything about one tool: parameters, price and the providers of the same job.',
    endpoint=ref('CatalogTool'), provider=ANY, siblings=array(ref('CatalogTool')), siblings_ranked=BOOLEAN,
    related_capabilities=ANY, routing=ANY, call_template=STRING, example_response=ANY, hints=array({'type': 'string'}))
add('HomeSummary', 'The account, the active team and its balance in millionths of a US dollar.',
    account=STRING, teams=INTEGER, team=STRING, role=STRING, catalog_tools=ANY, balance_micro=INTEGER,
    own_tools=array({'type': 'string'}))
add('BalanceSummary', "The team's prepaid balance in millionths of a US dollar.",
    org_id=INTEGER, balance_micro=INTEGER, balance_usd=ANY, promo_grant_micro=INTEGER, signup_credit=STRING,
    signup_credit_note=STRING, blocks=ANY, holds=ANY, entries=ANY)

for path, name in {'/catalog/search': 'CatalogSearchAnswer', '/catalog/endpoints/{endpoint_id}': 'CatalogToolDetails',
                   '/home': 'HomeSummary', '/orgs/{org_id}/balance': 'BalanceSummary'}.items():
    content = paths[path]['get']['responses']['200']['content']['application/json']
    if 'properties' in content['schema'] or '$ref' in content['schema']:
        raise SystemExit(f'Upstream now types the answer of {path}; remove the local schema')
    content['schema'] = ref(name)

# Drop the request models of the removed operations.
while True:
    text = json.dumps(spec)
    unused = [name for name in schemas if f'"#/components/schemas/{name}"' not in text]
    if not unused:
        break
    for name in unused:
        del schemas[name]

spec['servers'] = [{'url': 'https://treg.to'}]
# The document names no credential. The catalog answers without one, so a client must not ask for a key there.
spec['components']['securitySchemes'] = {'ApiKeyInHeader': {'type': 'apiKey', 'in': 'header', 'name': 'X-Treg-Token'}}
spec['security'] = [{'ApiKeyInHeader': []}]
for path, item in paths.items():
    if path.startswith('/catalog/') and path != '/catalog/daily-free':
        for operation in item.values():
            operation['security'] = []
destination.write_text(json.dumps(spec, indent=2, ensure_ascii=False) + '\n')
