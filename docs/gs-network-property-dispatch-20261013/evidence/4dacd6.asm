
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004dacd6 <_ZN12KNpcTemplateD1Ev@@Base+0x252c>:
  4dacd6:	55                   	push   rbp
  4dacd7:	48 89 e5             	mov    rbp,rsp
  4dacda:	53                   	push   rbx
  4dacdb:	48 83 ec 28          	sub    rsp,0x28
  4dacdf:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  4dace3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dace7:	48 05 80 68 00 00    	add    rax,0x6880
  4daced:	ba 48 00 00 00       	mov    edx,0x48
  4dacf2:	be 00 00 00 00       	mov    esi,0x0
  4dacf7:	48 89 c7             	mov    rdi,rax
  4dacfa:	e8 69 05 f7 ff       	call   44b268 <memset@plt>
  4dacff:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dad03:	48 8d 90 28 5f 00 00 	lea    rdx,[rax+0x5f28]
  4dad0a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dad0e:	48 89 c6             	mov    rsi,rax
  4dad11:	48 89 d7             	mov    rdi,rdx
  4dad14:	e8 2f f5 05 00       	call   53a248 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x897a>
  4dad19:	c7 45 e8 00 00 00 00 	mov    DWORD PTR [rbp-0x18],0x0
  4dad20:	e9 ac 00 00 00       	jmp    4dadd1 <_ZN12KNpcTemplateD1Ev@@Base+0x2627>
  4dad25:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  4dad2c:	e9 8d 00 00 00       	jmp    4dadbe <_ZN12KNpcTemplateD1Ev@@Base+0x2614>
  4dad31:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  4dad34:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4dad37:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  4dad3b:	48 98                	cdqe
  4dad3d:	48 63 ca             	movsxd rcx,edx
  4dad40:	48 89 c2             	mov    rdx,rax
  4dad43:	48 01 d2             	add    rdx,rdx
  4dad46:	48 01 c2             	add    rdx,rax
  4dad49:	48 8d 04 95 00 00 00 	lea    rax,[rdx*4+0x0]
  4dad50:	00 
  4dad51:	48 89 c2             	mov    rdx,rax
  4dad54:	48 89 c8             	mov    rax,rcx
  4dad57:	48 01 c0             	add    rax,rax
  4dad5a:	48 01 c8             	add    rax,rcx
  4dad5d:	48 c1 e0 05          	shl    rax,0x5
  4dad61:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  4dad65:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  4dad69:	48 05 40 5b 00 00    	add    rax,0x5b40
  4dad6f:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  4dad75:	8b 55 e8             	mov    edx,DWORD PTR [rbp-0x18]
  4dad78:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  4dad7b:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  4dad7f:	48 98                	cdqe
  4dad81:	48 63 ca             	movsxd rcx,edx
  4dad84:	48 89 c2             	mov    rdx,rax
  4dad87:	48 01 d2             	add    rdx,rdx
  4dad8a:	48 01 c2             	add    rdx,rax
  4dad8d:	48 8d 04 95 00 00 00 	lea    rax,[rdx*4+0x0]
  4dad94:	00 
  4dad95:	48 89 c2             	mov    rdx,rax
  4dad98:	48 89 c8             	mov    rax,rcx
  4dad9b:	48 01 c0             	add    rax,rax
  4dad9e:	48 01 c8             	add    rax,rcx
  4dada1:	48 c1 e0 05          	shl    rax,0x5
  4dada5:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  4dada9:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  4dadad:	48 05 40 5b 00 00    	add    rax,0x5b40
  4dadb3:	c7 40 04 00 00 00 00 	mov    DWORD PTR [rax+0x4],0x0
  4dadba:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  4dadbe:	83 7d ec 07          	cmp    DWORD PTR [rbp-0x14],0x7
  4dadc2:	0f 9e c0             	setle  al
  4dadc5:	84 c0                	test   al,al
  4dadc7:	0f 85 64 ff ff ff    	jne    4dad31 <_ZN12KNpcTemplateD1Ev@@Base+0x2587>
  4dadcd:	83 45 e8 01          	add    DWORD PTR [rbp-0x18],0x1
  4dadd1:	83 7d e8 03          	cmp    DWORD PTR [rbp-0x18],0x3
  4dadd5:	0f 9e c0             	setle  al
  4dadd8:	84 c0                	test   al,al
  4dadda:	0f 85 45 ff ff ff    	jne    4dad25 <_ZN12KNpcTemplateD1Ev@@Base+0x257b>
  4dade0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dade4:	c7 80 cc 5c 00 00 00 	mov    DWORD PTR [rax+0x5ccc],0x0
  4dadeb:	00 00 00 
  4dadee:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dadf2:	c7 80 d0 5c 00 00 00 	mov    DWORD PTR [rax+0x5cd0],0x0
  4dadf9:	00 00 00 
  4dadfc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dae00:	c7 80 d4 5c 00 00 00 	mov    DWORD PTR [rax+0x5cd4],0x0
  4dae07:	00 00 00 
  4dae0a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dae0e:	c7 80 c0 5c 00 00 00 	mov    DWORD PTR [rax+0x5cc0],0x0
  4dae15:	00 00 00 
  4dae18:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dae1c:	c7 80 c4 5c 00 00 00 	mov    DWORD PTR [rax+0x5cc4],0x0
  4dae23:	00 00 00 
  4dae26:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dae2a:	48 8d 90 48 51 00 00 	lea    rdx,[rax+0x5148]
  4dae31:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dae35:	48 89 c6             	mov    rsi,rax
  4dae38:	48 89 d7             	mov    rdi,rdx
  4dae3b:	e8 20 6b 06 00       	call   541960 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x10092>
  4dae40:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dae44:	48 8d 90 20 5b 00 00 	lea    rdx,[rax+0x5b20]
  4dae4b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dae4f:	48 89 c6             	mov    rsi,rax
  4dae52:	48 89 d7             	mov    rdi,rdx
  4dae55:	e8 b6 52 03 00       	call   510110 <_ZN15KPlayerEventManD1Ev@@Base+0xba>
  4dae5a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dae5e:	48 8d 90 c0 00 00 00 	lea    rdx,[rax+0xc0]
  4dae65:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dae69:	48 89 c6             	mov    rsi,rax
  4dae6c:	48 89 d7             	mov    rdi,rdx
  4dae6f:	e8 e2 7a 01 00       	call   4f2956 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9ad4>
  4dae74:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dae78:	48 8d 90 58 75 08 00 	lea    rdx,[rax+0x87558]
  4dae7f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dae83:	48 89 c6             	mov    rsi,rax
  4dae86:	48 89 d7             	mov    rdi,rdx
  4dae89:	e8 ae 22 56 00       	call   a3d13c <_ZN15KBattleRankViewD1Ev@@Base+0x94e0>
  4dae8e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dae92:	48 05 f8 74 08 00    	add    rax,0x874f8
  4dae98:	48 89 c7             	mov    rdi,rax
  4dae9b:	e8 8c b0 54 00       	call   a25f2c <_ZN9KChatCtrlD1Ev@@Base+0x3f750>
  4daea0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daea4:	c7 80 a0 75 08 00 00 	mov    DWORD PTR [rax+0x875a0],0x0
  4daeab:	00 00 00 
  4daeae:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daeb2:	c7 80 a4 75 08 00 00 	mov    DWORD PTR [rax+0x875a4],0x0
  4daeb9:	00 00 00 
  4daebc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daec0:	c7 80 d8 0b 09 00 00 	mov    DWORD PTR [rax+0x90bd8],0x0
  4daec7:	00 00 00 
  4daeca:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daece:	c6 80 dc 0b 09 00 00 	mov    BYTE PTR [rax+0x90bdc],0x0
  4daed5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daed9:	c7 80 e0 0b 09 00 00 	mov    DWORD PTR [rax+0x90be0],0x0
  4daee0:	00 00 00 
  4daee3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daee7:	66 c7 80 e4 0b 09 00 	mov    WORD PTR [rax+0x90be4],0x0
  4daeee:	00 00 
  4daef0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daef4:	66 c7 80 e6 0b 09 00 	mov    WORD PTR [rax+0x90be6],0x0
  4daefb:	00 00 
  4daefd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daf01:	48 8d 90 e8 0b 09 00 	lea    rdx,[rax+0x90be8]
  4daf08:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daf0c:	48 89 c6             	mov    rsi,rax
  4daf0f:	48 89 d7             	mov    rdi,rdx
  4daf12:	e8 89 87 5a 00       	call   a836a0 <_ZNSt6vectorISsSaISsEED1Ev@@Base+0x3360>
  4daf17:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daf1b:	c7 80 a8 03 00 00 02 	mov    DWORD PTR [rax+0x3a8],0x2
  4daf22:	00 00 00 
  4daf25:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daf29:	48 05 68 02 00 00    	add    rax,0x268
  4daf2f:	ba 02 00 00 00       	mov    edx,0x2
  4daf34:	be 00 00 00 00       	mov    esi,0x0
  4daf39:	48 89 c7             	mov    rdi,rax
  4daf3c:	e8 27 03 f7 ff       	call   44b268 <memset@plt>
  4daf41:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daf45:	48 8d 90 20 72 08 00 	lea    rdx,[rax+0x87220]
  4daf4c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daf50:	48 89 c6             	mov    rsi,rax
  4daf53:	48 89 d7             	mov    rdi,rdx
  4daf56:	e8 95 da 00 00       	call   4e89f0 <_ZN12KNpcTemplateD1Ev@@Base+0x10246>
  4daf5b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daf5f:	48 8d 90 08 10 09 00 	lea    rdx,[rax+0x91008]
  4daf66:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daf6a:	48 89 c6             	mov    rsi,rax
  4daf6d:	48 89 d7             	mov    rdi,rdx
  4daf70:	e8 c3 13 46 00       	call   93c338 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0xe04d>
  4daf75:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daf79:	48 8d 90 20 71 04 00 	lea    rdx,[rax+0x47120]
  4daf80:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daf84:	48 89 c6             	mov    rsi,rax
  4daf87:	48 89 d7             	mov    rdi,rdx
  4daf8a:	e8 41 3c 04 00       	call   51ebd0 <_ZN15KPlayerEventManD1Ev@@Base+0xeb7a>
  4daf8f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daf93:	48 8d 90 f0 5c 00 00 	lea    rdx,[rax+0x5cf0]
  4daf9a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daf9e:	48 89 c6             	mov    rsi,rax
  4dafa1:	48 89 d7             	mov    rdi,rdx
  4dafa4:	e8 f9 43 05 00       	call   52f3a2 <_ZN15KPlayerEventManD1Ev@@Base+0x1f34c>
  4dafa9:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dafad:	48 8d 90 b0 5e 00 00 	lea    rdx,[rax+0x5eb0]
  4dafb4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dafb8:	48 89 c6             	mov    rsi,rax
  4dafbb:	48 89 d7             	mov    rdi,rdx
  4dafbe:	e8 f9 de 8d 00       	call   db8ebc <_ZN20KGlobalValuesGsCacheD1Ev@@Base+0x611c>
  4dafc3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dafc7:	48 8d 90 d0 5f 00 00 	lea    rdx,[rax+0x5fd0]
  4dafce:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dafd2:	48 89 c6             	mov    rsi,rax
  4dafd5:	48 89 d7             	mov    rdi,rdx
  4dafd8:	e8 a3 c0 03 00       	call   517080 <_ZN15KPlayerEventManD1Ev@@Base+0x702a>
  4dafdd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dafe1:	48 8d 90 00 5f 00 00 	lea    rdx,[rax+0x5f00]
  4dafe8:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4dafec:	48 89 c6             	mov    rsi,rax
  4dafef:	48 89 d7             	mov    rdi,rdx
  4daff2:	e8 ab 4d 02 00       	call   4ffda2 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xc9fc>
  4daff7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4daffb:	48 8d 90 d8 52 00 00 	lea    rdx,[rax+0x52d8]
  4db002:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db006:	48 89 c6             	mov    rsi,rax
  4db009:	48 89 d7             	mov    rdi,rdx
  4db00c:	e8 8b d2 38 00       	call   86829c <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x2f062>
  4db011:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db015:	c7 80 6c 68 00 00 00 	mov    DWORD PTR [rax+0x686c],0x0
  4db01c:	00 00 00 
  4db01f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db023:	c7 80 20 5f 00 00 00 	mov    DWORD PTR [rax+0x5f20],0x0
  4db02a:	00 00 00 
  4db02d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db031:	c7 80 24 5f 00 00 01 	mov    DWORD PTR [rax+0x5f24],0x1
  4db038:	00 00 00 
  4db03b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db03f:	c7 80 a0 71 08 00 00 	mov    DWORD PTR [rax+0x871a0],0x0
  4db046:	00 00 00 
  4db049:	e8 8e 7f 01 00       	call   4f2fdc <_ZN19KPlayerRestrictions27_ProcessUseItemRestrictionsEi@@Base+0x1d0>
  4db04e:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  4db052:	89 82 18 73 08 00    	mov    DWORD PTR [rdx+0x87318],eax
  4db058:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db05c:	48 05 b0 72 08 00    	add    rax,0x872b0
  4db062:	48 89 c7             	mov    rdi,rax
  4db065:	e8 72 7d 01 00       	call   4f2ddc <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x9f5a>
  4db06a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db06e:	48 05 e8 72 08 00    	add    rax,0x872e8
  4db074:	48 89 c7             	mov    rdi,rax
  4db077:	e8 7c 96 01 00       	call   4f46f8 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1352>
  4db07c:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db080:	48 8d 90 c8 0f 09 00 	lea    rdx,[rax+0x90fc8]
  4db087:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db08b:	48 89 c6             	mov    rsi,rax
  4db08e:	48 89 d7             	mov    rdi,rdx
  4db091:	e8 96 81 40 00       	call   8e322c <_ZN12KSG_ExtPointD1Ev@@Base+0x7480>
  4db096:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db09a:	48 8d 90 28 73 08 00 	lea    rdx,[rax+0x87328]
  4db0a1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db0a5:	48 89 c6             	mov    rsi,rax
  4db0a8:	48 89 d7             	mov    rdi,rdx
  4db0ab:	e8 6c 73 41 00       	call   8f241c <_ZN18KAntiBotSignConfigD1Ev@@Base+0x2b76>
  4db0b0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db0b4:	48 05 c8 0e 09 00    	add    rax,0x90ec8
  4db0ba:	48 89 c7             	mov    rdi,rax
  4db0bd:	e8 4e 2b 45 00       	call   92dc10 <_ZN16KAntiBotSignMadeD1Ev@@Base+0xe0>
  4db0c2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db0c6:	48 05 48 10 09 00    	add    rax,0x91048
  4db0cc:	48 89 c7             	mov    rdi,rax
  4db0cf:	e8 02 7a 4a 00       	call   982ad6 <_Z31FunCheckRecordByDetectorAndTimeR20ANTIBOT_RECORD_IONFOjj@@Base+0x547eb>
  4db0d4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db0d8:	c7 80 a0 03 00 00 00 	mov    DWORD PTR [rax+0x3a0],0x0
  4db0df:	00 00 00 
  4db0e2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db0e6:	c7 80 a4 03 00 00 00 	mov    DWORD PTR [rax+0x3a4],0x0
  4db0ed:	00 00 00 
  4db0f0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db0f4:	c7 80 20 73 08 00 00 	mov    DWORD PTR [rax+0x87320],0x0
  4db0fb:	00 00 00 
  4db0fe:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db102:	c6 80 bc 00 00 00 01 	mov    BYTE PTR [rax+0xbc],0x1
  4db109:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db10d:	c7 80 f0 68 00 00 00 	mov    DWORD PTR [rax+0x68f0],0x0
  4db114:	00 00 00 
  4db117:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db11b:	c7 80 7c 03 00 00 00 	mov    DWORD PTR [rax+0x37c],0x0
  4db122:	00 00 00 
  4db125:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db129:	c7 80 08 71 04 00 00 	mov    DWORD PTR [rax+0x47108],0x0
  4db130:	00 00 00 
  4db133:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db137:	c7 80 0c 71 04 00 00 	mov    DWORD PTR [rax+0x4710c],0x0
  4db13e:	00 00 00 
  4db141:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db145:	c7 80 10 71 04 00 00 	mov    DWORD PTR [rax+0x47110],0x0
  4db14c:	00 00 00 
  4db14f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db153:	c7 80 b4 00 00 00 00 	mov    DWORD PTR [rax+0xb4],0x0
  4db15a:	00 00 00 
  4db15d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db161:	c7 80 b0 00 00 00 00 	mov    DWORD PTR [rax+0xb0],0x0
  4db168:	00 00 00 
  4db16b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db16f:	48 c7 80 a0 00 00 00 	mov    QWORD PTR [rax+0xa0],0x0
  4db176:	00 00 00 00 
  4db17a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db17e:	48 c7 80 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],0x0
  4db185:	00 00 00 00 
  4db189:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db18d:	c7 80 14 71 04 00 00 	mov    DWORD PTR [rax+0x47114],0x0
  4db194:	00 00 00 
  4db197:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db19b:	c7 80 18 71 04 00 00 	mov    DWORD PTR [rax+0x47118],0x0
  4db1a2:	00 00 00 
  4db1a5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db1a9:	c7 80 1c 71 04 00 00 	mov    DWORD PTR [rax+0x4711c],0x0
  4db1b0:	00 00 00 
  4db1b3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db1b7:	c7 80 a4 71 08 00 00 	mov    DWORD PTR [rax+0x871a4],0x0
  4db1be:	00 00 00 
  4db1c1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db1c5:	48 83 c0 70          	add    rax,0x70
  4db1c9:	48 89 c7             	mov    rdi,rax
  4db1cc:	e8 55 88 01 00       	call   4f3a26 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x680>
  4db1d1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db1d5:	c7 80 50 68 00 00 00 	mov    DWORD PTR [rax+0x6850],0x0
  4db1dc:	00 00 00 
  4db1df:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db1e3:	c7 80 54 68 00 00 00 	mov    DWORD PTR [rax+0x6854],0x0
  4db1ea:	00 00 00 
  4db1ed:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db1f1:	48 05 e0 02 00 00    	add    rax,0x2e0
  4db1f7:	48 89 c7             	mov    rdi,rax
  4db1fa:	e8 13 95 01 00       	call   4f4712 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x136c>
  4db1ff:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db203:	c7 80 d8 02 00 00 00 	mov    DWORD PTR [rax+0x2d8],0x0
  4db20a:	00 00 00 
  4db20d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db211:	c7 80 c8 5f 00 00 00 	mov    DWORD PTR [rax+0x5fc8],0x0
  4db218:	00 00 00 
  4db21b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db21f:	c7 80 f4 68 00 00 00 	mov    DWORD PTR [rax+0x68f4],0x0
  4db226:	00 00 00 
  4db229:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db22d:	c6 80 d4 02 00 00 00 	mov    BYTE PTR [rax+0x2d4],0x0
  4db234:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db238:	c7 80 50 11 09 00 00 	mov    DWORD PTR [rax+0x91150],0x0
  4db23f:	00 00 00 
  4db242:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db246:	c7 80 28 68 00 00 00 	mov    DWORD PTR [rax+0x6828],0x0
  4db24d:	00 00 00 
  4db250:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db254:	c7 80 2c 68 00 00 00 	mov    DWORD PTR [rax+0x682c],0x0
  4db25b:	00 00 00 
  4db25e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db262:	48 8d 90 38 68 00 00 	lea    rdx,[rax+0x6838]
  4db269:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db26d:	48 89 c6             	mov    rsi,rax
  4db270:	48 89 d7             	mov    rdi,rdx
  4db273:	e8 e0 ed 5c 00       	call   aaa058 <_ZNSt6vectorIN15KPlayerMomentum18MomentumChangeRuleESaIS1_EED1Ev@@Base+0x151ea>
  4db278:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db27c:	48 05 78 11 09 00    	add    rax,0x91178
  4db282:	ba 00 18 00 00       	mov    edx,0x1800
  4db287:	be 00 00 00 00       	mov    esi,0x0
  4db28c:	48 89 c7             	mov    rdi,rax
  4db28f:	e8 d4 ff f6 ff       	call   44b268 <memset@plt>
  4db294:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db298:	c7 80 64 71 08 00 ff 	mov    DWORD PTR [rax+0x87164],0xffffffff
  4db29f:	ff ff ff 
  4db2a2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db2a6:	c7 80 68 71 08 00 00 	mov    DWORD PTR [rax+0x87168],0x0
  4db2ad:	00 00 00 
  4db2b0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db2b4:	c7 80 6c 71 08 00 00 	mov    DWORD PTR [rax+0x8716c],0x0
  4db2bb:	00 00 00 
  4db2be:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db2c2:	c7 80 70 71 08 00 00 	mov    DWORD PTR [rax+0x87170],0x0
  4db2c9:	00 00 00 
  4db2cc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db2d0:	c7 80 74 71 08 00 00 	mov    DWORD PTR [rax+0x87174],0x0
  4db2d7:	00 00 00 
  4db2da:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db2de:	48 8d 90 a0 01 00 00 	lea    rdx,[rax+0x1a0]
  4db2e5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db2e9:	48 89 c6             	mov    rsi,rax
  4db2ec:	48 89 d7             	mov    rdi,rdx
  4db2ef:	e8 82 d5 34 00       	call   828876 <_ZN8KPiPCoreD1Ev@@Base+0x1aa60>
  4db2f4:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db2f8:	48 05 a8 75 08 00    	add    rax,0x875a8
  4db2fe:	48 89 c7             	mov    rdi,rax
  4db301:	e8 26 4c 59 00       	call   a6ff2c <_ZN16KPlayerTitleData9CreateInsEv@@Base+0x18876>
  4db306:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db30a:	48 05 90 72 08 00    	add    rax,0x87290
  4db310:	ba 10 00 00 00       	mov    edx,0x10
  4db315:	be 00 00 00 00       	mov    esi,0x0
  4db31a:	48 89 c7             	mov    rdi,rax
  4db31d:	e8 46 ff f6 ff       	call   44b268 <memset@plt>
  4db322:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db326:	48 05 a0 72 08 00    	add    rax,0x872a0
  4db32c:	ba 10 00 00 00       	mov    edx,0x10
  4db331:	be 00 00 00 00       	mov    esi,0x0
  4db336:	48 89 c7             	mov    rdi,rax
  4db339:	e8 2a ff f6 ff       	call   44b268 <memset@plt>
  4db33e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db342:	48 05 04 03 00 00    	add    rax,0x304
  4db348:	ba 48 00 00 00       	mov    edx,0x48
  4db34d:	be 00 00 00 00       	mov    esi,0x0
  4db352:	48 89 c7             	mov    rdi,rax
  4db355:	e8 0e ff f6 ff       	call   44b268 <memset@plt>
  4db35a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db35e:	c7 80 b8 00 00 00 00 	mov    DWORD PTR [rax+0xb8],0x0
  4db365:	00 00 00 
  4db368:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db36c:	c7 80 e0 68 00 00 00 	mov    DWORD PTR [rax+0x68e0],0x0
  4db373:	00 00 00 
  4db376:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db37a:	c7 80 e4 68 00 00 00 	mov    DWORD PTR [rax+0x68e4],0x0
  4db381:	00 00 00 
  4db384:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db388:	c7 80 e8 68 00 00 00 	mov    DWORD PTR [rax+0x68e8],0x0
  4db38f:	00 00 00 
  4db392:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db396:	c7 80 ec 68 00 00 00 	mov    DWORD PTR [rax+0x68ec],0x0
  4db39d:	00 00 00 
  4db3a0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db3a4:	48 05 c8 68 00 00    	add    rax,0x68c8
  4db3aa:	48 89 c7             	mov    rdi,rax
  4db3ad:	e8 84 93 01 00       	call   4f4736 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x1390>
  4db3b2:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db3b6:	48 8d 90 a8 71 08 00 	lea    rdx,[rax+0x871a8]
  4db3bd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db3c1:	48 89 c6             	mov    rsi,rax
  4db3c4:	48 89 d7             	mov    rdi,rdx
  4db3c7:	e8 40 28 5b 00       	call   a8dc0c <_ZN22KMasterPrenticeProcess18_dragon_boat_pointERi@@Base+0x9bc2>
  4db3cc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db3d0:	48 8d 90 e0 71 08 00 	lea    rdx,[rax+0x871e0]
  4db3d7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db3db:	48 89 c6             	mov    rsi,rax
  4db3de:	48 89 d7             	mov    rdi,rdx
  4db3e1:	e8 a6 8b 14 00       	call   623f8c <_ZN16KCharacterConfigD1Ev@@Base+0x6742>
  4db3e6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db3ea:	48 8d 90 60 10 09 00 	lea    rdx,[rax+0x91060]
  4db3f1:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db3f5:	48 89 c6             	mov    rsi,rax
  4db3f8:	48 89 d7             	mov    rdi,rdx
  4db3fb:	e8 9a b4 5d 00       	call   ab689a <_ZNSt6vectorIN15KPlayerMomentum18MomentumChangeRuleESaIS1_EED1Ev@@Base+0x21a2c>
  4db400:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db404:	48 05 30 11 09 00    	add    rax,0x91130
  4db40a:	48 89 c7             	mov    rdi,rax
  4db40d:	e8 48 93 01 00       	call   4f475a <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x13b4>
  4db412:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db416:	c7 80 48 11 09 00 00 	mov    DWORD PTR [rax+0x91148],0x0
  4db41d:	00 00 00 
  4db420:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db424:	c7 80 4c 11 09 00 00 	mov    DWORD PTR [rax+0x9114c],0x0
  4db42b:	00 00 00 
  4db42e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db432:	48 8d 90 88 0e 09 00 	lea    rdx,[rax+0x90e88]
  4db439:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db43d:	48 89 c6             	mov    rsi,rax
  4db440:	48 89 d7             	mov    rdi,rdx
  4db443:	e8 1a e1 00 00       	call   4e9562 <_ZN19KPlayerRestrictions29_ProcessTitleAttrRestrictionsEi@@Base+0x6e0>
  4db448:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db44c:	48 8d 90 d0 10 09 00 	lea    rdx,[rax+0x910d0]
  4db453:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db457:	48 89 c6             	mov    rsi,rax
  4db45a:	48 89 d7             	mov    rdi,rdx
  4db45d:	e8 f0 1d 6f 00       	call   bcd252 <_ZN19KPlayerRegularClearD1Ev@@Base+0x14ada>
  4db462:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db466:	48 05 58 11 09 00    	add    rax,0x91158
  4db46c:	48 89 c7             	mov    rdi,rax
  4db46f:	e8 6e 04 6b 00       	call   b8b8e2 <_ZN7KPetCfgD1Ev@@Base+0x9792>
  4db474:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db478:	48 05 68 11 09 00    	add    rax,0x91168
  4db47e:	48 89 c7             	mov    rdi,rax
  4db481:	e8 02 c5 6b 00       	call   b97988 <_ZN7KPetCfgD1Ev@@Base+0x15838>
  4db486:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db48a:	c7 80 78 29 09 00 00 	mov    DWORD PTR [rax+0x92978],0x0
  4db491:	00 00 00 
  4db494:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db498:	48 05 98 29 09 00    	add    rax,0x92998
  4db49e:	48 89 c7             	mov    rdi,rax
  4db4a1:	e8 76 c3 7a 00       	call   c8781c <_ZN18KEquipEvolutionCfgD1Ev@@Base+0x851a>
  4db4a6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db4aa:	48 c7 80 a8 29 09 00 	mov    QWORD PTR [rax+0x929a8],0x0
  4db4b1:	00 00 00 00 
  4db4b5:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db4b9:	c7 80 60 71 08 00 00 	mov    DWORD PTR [rax+0x87160],0x0
  4db4c0:	00 00 00 
  4db4c3:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db4c7:	48 8d 90 10 2a 09 00 	lea    rdx,[rax+0x92a10]
  4db4ce:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db4d2:	48 89 c6             	mov    rsi,rax
  4db4d5:	48 89 d7             	mov    rdi,rdx
  4db4d8:	e8 a1 83 82 00       	call   d0387e <_ZN13KSystemNoticeD1Ev@@Base+0x80c>
  4db4dd:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db4e1:	c7 80 48 2a 09 00 00 	mov    DWORD PTR [rax+0x92a48],0x0
  4db4e8:	00 00 00 
  4db4eb:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db4ef:	48 8d 88 50 2a 09 00 	lea    rcx,[rax+0x92a50]
  4db4f6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db4fa:	ba 00 00 00 00       	mov    edx,0x0
  4db4ff:	48 89 c6             	mov    rsi,rax
  4db502:	48 89 cf             	mov    rdi,rcx
  4db505:	e8 68 0a 83 00       	call   d0bf72 <_ZN13KSystemNoticeD1Ev@@Base+0x8f00>
  4db50a:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db50e:	48 8d 90 a0 2a 09 00 	lea    rdx,[rax+0x92aa0]
  4db515:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db519:	48 89 c6             	mov    rsi,rax
  4db51c:	48 89 d7             	mov    rdi,rdx
  4db51f:	e8 56 86 83 00       	call   d13b7a <_ZN14KVipCardConfigD1Ev@@Base+0x504>
  4db524:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db528:	48 8d 90 a8 2a 09 00 	lea    rdx,[rax+0x92aa8]
  4db52f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db533:	48 89 c6             	mov    rsi,rax
  4db536:	48 89 d7             	mov    rdi,rdx
  4db539:	e8 f6 fe 83 00       	call   d1b434 <_ZN15KLuckyBoxConfigD1Ev@@Base+0x436>
  4db53e:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db542:	48 8d 90 70 2c 09 00 	lea    rdx,[rax+0x92c70]
  4db549:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db54d:	48 89 c6             	mov    rsi,rax
  4db550:	48 89 d7             	mov    rdi,rdx
  4db553:	e8 92 70 84 00       	call   d225ea <_ZN13KJbzBoxConfigD1Ev@@Base+0x444>
  4db558:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db55c:	48 8d 90 b0 29 09 00 	lea    rdx,[rax+0x929b0]
  4db563:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db567:	48 89 c6             	mov    rsi,rax
  4db56a:	48 89 d7             	mov    rdi,rdx
  4db56d:	e8 00 99 7d 00       	call   cb4e72 <_ZN17KFightTeamManager24On_eTEAM_OPER_SYNC_SCOREEyPhj@@Base+0x14f84>
  4db572:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db576:	48 8d 90 38 2e 09 00 	lea    rdx,[rax+0x92e38]
  4db57d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db581:	48 89 c6             	mov    rsi,rax
  4db584:	48 89 d7             	mov    rdi,rdx
  4db587:	e8 7a 4e 85 00       	call   d30406 <_ZN19KEquipRecycleConfigD1Ev@@Base+0x167a>
  4db58c:	e8 c9 20 89 00       	call   d6d65a <_ZN12KEventCenterD1Ev@@Base+0xf2>
  4db591:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  4db595:	48 89 d6             	mov    rsi,rdx
  4db598:	48 89 c7             	mov    rdi,rax
  4db59b:	e8 da 33 89 00       	call   d6e97a <_ZN12KEventCenterD1Ev@@Base+0x1412>
  4db5a0:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db5a4:	48 05 5c 2e 09 00    	add    rax,0x92e5c
  4db5aa:	ba 08 00 00 00       	mov    edx,0x8
  4db5af:	be 00 00 00 00       	mov    esi,0x0
  4db5b4:	48 89 c7             	mov    rdi,rax
  4db5b7:	e8 ac fc f6 ff       	call   44b268 <memset@plt>
  4db5bc:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db5c0:	48 8d 90 68 2e 09 00 	lea    rdx,[rax+0x92e68]
  4db5c7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  4db5cb:	48 89 c6             	mov    rsi,rax
  4db5ce:	48 89 d7             	mov    rdi,rdx
  4db5d1:	e8 54 39 8c 00       	call   d9ef2a <_ZN4KMisD1Ev@@Base+0x26758>
  4db5d6:	48 83 c4 28          	add    rsp,0x28
  4db5da:	5b                   	pop    rbx
  4db5db:	c9                   	leave
  4db5dc:	c3                   	ret
