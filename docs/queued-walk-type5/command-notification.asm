
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005af9d0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e102>:
  5af9d0:	89 c2                	mov    edx,eax
  5af9d2:	c1 e2 10             	shl    edx,0x10
  5af9d5:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af9d9:	89 90 fc 12 00 00    	mov    DWORD PTR [rax+0x12fc],edx
  5af9df:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af9e3:	48 89 c7             	mov    rdi,rax
  5af9e6:	e8 03 a5 f0 ff       	call   4b9eee <Decrypt@@Base+0xc71f>
  5af9eb:	85 c0                	test   eax,eax
  5af9ed:	0f 95 c0             	setne  al
  5af9f0:	84 c0                	test   al,al
  5af9f2:	0f 84 a7 00 00 00    	je     5afa9f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e1d1>
  5af9f8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5af9fc:	48 89 c7             	mov    rdi,rax
  5af9ff:	e8 90 01 05 00       	call   5ffb94 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0x600>
  5afa04:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  5afa08:	48 83 7d e8 00       	cmp    QWORD PTR [rbp-0x18],0x0
  5afa0d:	0f 84 fb 00 00 00    	je     5afb0e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e240>
  5afa13:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5afa17:	8b 98 20 5b 00 00    	mov    ebx,DWORD PTR [rax+0x5b20]
  5afa1d:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa21:	48 89 c7             	mov    rdi,rax
  5afa24:	e8 a1 a4 f0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  5afa29:	39 c3                	cmp    ebx,eax
  5afa2b:	0f 95 c0             	setne  al
  5afa2e:	84 c0                	test   al,al
  5afa30:	0f 84 db 00 00 00    	je     5afb11 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e243>
  5afa36:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa3a:	8b b0 04 13 00 00    	mov    esi,DWORD PTR [rax+0x1304]
  5afa40:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa44:	8b 98 00 13 00 00    	mov    ebx,DWORD PTR [rax+0x1300]
  5afa4a:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa4e:	44 8b 80 fc 12 00 00 	mov    r8d,DWORD PTR [rax+0x12fc]
  5afa55:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa59:	8b b8 f8 12 00 00    	mov    edi,DWORD PTR [rax+0x12f8]
  5afa5f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa63:	8b 88 f4 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f4]
  5afa69:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa6d:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5afa73:	0f b6 d0             	movzx  edx,al
  5afa76:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afa7a:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  5afa7e:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5afa81:	45 89 c1             	mov    r9d,r8d
  5afa84:	41 89 f8             	mov    r8d,edi
  5afa87:	48 89 c6             	mov    rsi,rax
  5afa8a:	48 8b 05 57 cf 8d 01 	mov    rax,QWORD PTR [rip+0x18dcf57]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5afa91:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5afa98:	e8 bd 98 09 00       	call   64935a <_ZN11KResListSvrD1Ev@@Base+0x1f1aa>
  5afa9d:	eb 73                	jmp    5afb12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e244>
  5afa9f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afaa3:	8b b0 04 13 00 00    	mov    esi,DWORD PTR [rax+0x1304]
  5afaa9:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afaad:	8b 98 00 13 00 00    	mov    ebx,DWORD PTR [rax+0x1300]
  5afab3:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afab7:	44 8b 80 fc 12 00 00 	mov    r8d,DWORD PTR [rax+0x12fc]
  5afabe:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afac2:	8b b8 f8 12 00 00    	mov    edi,DWORD PTR [rax+0x12f8]
  5afac8:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afacc:	8b 88 f4 12 00 00    	mov    ecx,DWORD PTR [rax+0x12f4]
  5afad2:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afad6:	8b 80 f0 12 00 00    	mov    eax,DWORD PTR [rax+0x12f0]
  5afadc:	0f b6 d0             	movzx  edx,al
  5afadf:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  5afae3:	89 74 24 08          	mov    DWORD PTR [rsp+0x8],esi
  5afae7:	89 1c 24             	mov    DWORD PTR [rsp],ebx
  5afaea:	45 89 c1             	mov    r9d,r8d
  5afaed:	41 89 f8             	mov    r8d,edi
  5afaf0:	48 89 c6             	mov    rsi,rax
  5afaf3:	48 8b 05 ee ce 8d 01 	mov    rax,QWORD PTR [rip+0x18dceee]        # 1e8c9e8 <g_GlobalFunction@@Base-0x27e4d8>
  5afafa:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  5afb01:	e8 54 98 09 00       	call   64935a <_ZN11KResListSvrD1Ev@@Base+0x1f1aa>
  5afb06:	eb 0a                	jmp    5afb12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e244>
  5afb08:	90                   	nop
  5afb09:	eb 07                	jmp    5afb12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e244>
  5afb0b:	90                   	nop
  5afb0c:	eb 04                	jmp    5afb12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e244>
  5afb0e:	90                   	nop
  5afb0f:	eb 01                	jmp    5afb12 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x7e244>
  5afb11:	90                   	nop
  5afb12:	48 83 c4 68          	add    rsp,0x68
  5afb16:	5b                   	pop    rbx
  5afb17:	c9                   	leave
  5afb18:	c3                   	ret
  5afb19:	90                   	nop
  5afb1a:	55                   	push   rbp
  5afb1b:	48 89 e5             	mov    rbp,rsp
  5afb1e:	41 55                	push   r13
