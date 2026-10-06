-- NEW finite source module, same-player synchronous local dispatch.
	itempart_book			= 11;	-- 秘籍
function gf_SetTaskByte(nTaskID,nByte,nValue,nAccess)
	if not nValue or nValue > 255 then
		print("ERROR:gf_SetTaskByte nValue > 255 or nil");
	end
	nAccess = nAccess or 0;
	SetTask(nTaskID,SetByte(GetTask(nTaskID),nByte,nValue),nAccess);
end;
LevelTianMingItem = {
	--,等级	,潜能点	,每级天命	,等级天命	},
	{1		,0		,0			,0			},
	{2		,3		,0			,0			},
	{3		,3		,0			,0			},
	{4		,3		,0			,0			},
	{5		,3		,0			,0			},
	{6		,3		,0			,0			},
	{7		,3		,0			,0			},
	{8		,3		,0			,0			},
	{9		,3		,0			,0			},
	{10		,4		,0			,0			},
	{11		,4		,0			,0			},
	{12		,4		,0			,0			},
	{13		,4		,0			,0			},
	{14		,4		,0			,0			},
	{15		,4		,0			,0			},
	{16		,4		,0			,0			},
	{17		,4		,0			,0			},
	{18		,4		,0			,0			},
	{19		,4		,0			,0			},
	{20		,5		,0			,0			},
	{21		,5		,0			,0			},
	{22		,5		,0			,0			},
	{23		,5		,0			,0			},
	{24		,5		,0			,0			},
	{25		,5		,0			,0			},
	{26		,5		,0			,0			},
	{27		,5		,0			,0			},
	{28		,5		,0			,0			},
	{29		,5		,0			,0			},
	{30		,6		,0			,0			},
	{31		,6		,0			,0			},
	{32		,6		,0			,0			},
	{33		,6		,0			,0			},
	{34		,6		,0			,0			},
	{35		,6		,0			,0			},
	{36		,6		,0			,0			},
	{37		,6		,0			,0			},
	{38		,6		,0			,0			},
	{39		,6		,0			,0			},
	{40		,7		,0			,0			},
	{41		,7		,0			,0			},
	{42		,7		,0			,0			},
	{43		,7		,0			,0			},
	{44		,7		,0			,0			},
	{45		,7		,0			,0			},
	{46		,7		,0			,0			},
	{47		,7		,0			,0			},
	{48		,7		,0			,0			},
	{49		,7		,0			,0			},
	{50		,8		,0			,0			},
	{51		,8		,0			,0			},
	{52		,8		,0			,0			},
	{53		,8		,0			,0			},
	{54		,8		,0			,0			},
	{55		,8		,0			,0			},
	{56		,8		,0			,0			},
	{57		,8		,0			,0			},
	{58		,8		,0			,0			},
	{59		,8		,0			,0			},
	{60		,9		,0			,0			},
	{61		,9		,0			,0			},
	{62		,9		,0			,0			},
	{63		,9		,0			,0			},
	{64		,9		,0			,0			},
	{65		,9		,0			,0			},
	{66		,9		,0			,0			},
	{67		,9		,0			,0			},
	{68		,9		,0			,0			},
	{69		,9		,0			,0			},
	{70		,10		,30			,30			},
	{71		,10		,2			,32			},
	{72		,10		,2			,34			},
	{73		,10		,2			,36			},
	{74		,10		,2			,38			},
	{75		,10		,2			,40			},
	{76		,10		,2			,42			},
	{77		,10		,2			,44			},
	{78		,10		,3			,47			},
	{79		,10		,3			,50			},
	{80		,11		,3			,53			},
	{81		,11		,3			,56			},
	{82		,11		,3			,59			},
	{83		,11		,3			,62			},
	{84		,11		,3			,65			},
	{85		,11		,3			,68			},
	{86		,11		,3			,71			},
	{87		,11		,3			,74			},
	{88		,11		,3			,77			},
	{89		,11		,3			,80			},
	{90		,12		,5			,85			},
	{91		,12		,5			,90			},
	{92		,12		,5			,95			},
	{93		,12		,5			,100		},
	{94		,12		,5			,105		},
	{95		,12		,5			,110		},
	{96		,12		,5			,115		},
	{97		,12		,5			,120		},
	{98		,12		,5			,125		},
	{99		,12		,5			,130		},
	{100	,8		,5			,135		},
	{101	,8		,5			,140		},
	{102	,8		,5			,145		},
	{103	,8		,5			,150		},
	{104	,8		,5			,155		},
	{105	,8		,5			,160		},
	{106	,8		,5			,165		},
	{107	,8		,5			,170		},
	{108	,8		,5			,175		},
	{109	,8		,5			,180		},
	{110	,8		,5			,185		},
	{111	,8		,5			,190		},
	{112	,8		,5			,195		},
	{113	,8		,5			,200		},
	{114	,8		,5			,205		},
	{115	,8		,5			,210		},
	{116	,8		,5			,215		},
	{117	,8		,5			,220		},
	{118	,8		,5			,225		},
	{119	,8		,5			,230		},
	{120	,8		,5			,235		},
}



function levelTianMing()--天命
	local cLevel = 	GetLevel()
	if cLevel == 99 then --服务器最大等级限制
		ForbitLevelUp(1);	--禁止升级
	end;

	local n = CreateTrigger(1, 2024, 2024)
	ContinueTimer(n)

	if cLevel < 70 then
		return 0;
	end;	
	local cTianMing = LevelTianMingItem[cLevel][4]--天命等级加成	
	local nTianMing = GetTask(3510) --获取天命点数变量
	local ntianmingdian = nTianMing+cTianMing
	CastState("state_destiny_attack_point_add", ntianmingdian, -1, 1, 122745);--天命buff增加	
	CastState("state_ignore_poison_damage", 100, -1, 1, 222890);--永久无视毒	
	gf_SetTaskByte(1538, 1, 0);	--剑尊的转生修复问题不管了全部修	
	if GetPKEnmityState() > 0 then
		Talk(1,"","<color=green>系统提示<color>：卡切磋状态了强制重上！");
		NewWorld(100, 1414 ,2985)
	    SetFightState(0);	
	end		
end
function OnLevelUp(previousLevel)
--		do return end
--		NG_OnLevelUp(previousLevel);
--		GL_OnLevelUp()
levelTianMing(); -- NEW same-player finite local dispatch--上线天命判断增加

 
end
enumCCDT_Item_Book_Appendix = 65536 + 1
function OnTimer()
--event_reminder()--低血量警告
onreadingbookapp()--真武检测
--doskill()--技能检测
end;
function onreadingbookapp()
local nPidxNpc = PIdx2NpcIdx(PlayerIndex);
local nNpcState = GetNpcBehaveStatus(nPidxNpc);
local bookIdx = GetPlayerEquipIndex(itempart_book);
local nDelay = 1 - (GetTime() - GetTask(2499))
if nDelay < 0 then
if GetSubData(1, bookIdx, enumCCDT_Item_Book_Appendix, -1) and nNpcState == 17 then
    SetReadSpeed(9999999)
	SetTask(2499,GetTime())	
end
end
end;
