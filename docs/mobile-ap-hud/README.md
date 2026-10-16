# Actual held owner AP / stamina HUD

Original jian2Code 28a9d045 Unit reads AP/MaxAP at signed I64 slots11/12. MainWindow.RefreshPhysicalPower (1353–1364) writes actual AP/MaxAP to JlLbl and uses AP/MaxAP when maximum is nonzero, otherwise zero fill. GS GetStamina E552AF reads attr11; RestoreStamina E3DE75 copies attr10 to11. This resource is labelled 体力, distinct from life-skill currency 精力/气力.

The candidate consumes nullable CurrentAp/CurrentMaxAp/CurrentApRatio from the paired actual82 presentation. Unknown or retired scope displays an em dash and zero fill; legitimate zero/positive maximum remains a known empty resource. No synthetic default is displayed. The existing retained MainWindow myJlSlider/JlLbl art is reused below MP; experience is shifted down one row. This compact placement is NEW Godot arrangement. Its original JSON proves JlLbl is a child of myJlSlider, so moving and reanchoring the slider preserves the source label.

Dependency: MP HUD frozen client/UI/GameUi.MobileBootstrap.cs SHA256 090ed623eb3c0799fe07c636c62904302e93b10280263a4c0fcad2cbbacdc682, plus the paired AP presentation and actual owner82 producer. No other HUD mode is changed. Only entry/re-entry held data is exposed; stamina use/regeneration is not enabled. Like existing HP/MP, original43 may retain the prior Hero until actual44 scope retirement.

Validation: real Godot.NET.Sdk 4.6.3 Debug driver18287 naturally exited0, zero warnings/errors; all771 source/project inputs matched before and after. Actual combined Host driver29310 independently passed55 TCP checks. No scene or visual acceptance is claimed.
