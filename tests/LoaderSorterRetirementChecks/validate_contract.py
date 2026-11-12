import json, math
from pathlib import Path
D=json.loads(Path(__file__).with_name("EXPECTED.json").read_text())
def validate(report, work, engine, terminal):
    assert type(terminal) is int and terminal == 0, "engine_terminal"
    keys={"checks","loaded_production_mvid","synthetic_empty_nodes","map_load_called","png_decoded","mesh_resources_created","global_resource_release_proven","main_executed"}
    assert set(report)==keys, "report_keys"
    assert report["checks"]==D["labels"], "checks"
    assert report["loaded_production_mvid"]==D["production_mvid"], "identity"
    assert report["synthetic_empty_nodes"] is True, "empty_nodes"
    for k in keys-{"checks","loaded_production_mvid","synthetic_empty_nodes"}: assert report[k] is False, k
    expected=["RETIREMENT MODULE "+D["production_mvid"]]+["CHECK "+x for x in D["labels"]]+["PASS LOADER SORTER RETIREMENT 6"]
    for log in (work,engine):
        assert isinstance(log,bytes) and len(log)<=65536, "log_bound"
        # Only LF-separated UTF-8 lines. Empty lines allowed; no whitespace trimming.
        lines=log.decode("utf-8",errors="strict").split("\n")
        banner="Godot Engine v4.6.3.stable.mono.official.7d41c59c4 - https://godotengine.org"
        assert lines and lines[0]==banner, "exact first-line banner"
        actual=[x for x in lines[1:] if x!=""]
        assert actual==expected, "complete ordered nonempty lines"
    assert work==engine, "dual_log_bytes"
    return True
