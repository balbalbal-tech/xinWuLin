
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000006da5a6 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1029c>:
  6da5a6:	55                   	push   rbp
  6da5a7:	48 89 e5             	mov    rbp,rsp
  6da5aa:	41 57                	push   r15
  6da5ac:	41 56                	push   r14
  6da5ae:	41 55                	push   r13
  6da5b0:	41 54                	push   r12
  6da5b2:	53                   	push   rbx
  6da5b3:	48 81 ec 68 02 00 00 	sub    rsp,0x268
  6da5ba:	48 89 bd 88 fd ff ff 	mov    QWORD PTR [rbp-0x278],rdi
  6da5c1:	48 89 b5 80 fd ff ff 	mov    QWORD PTR [rbp-0x280],rsi
  6da5c8:	89 95 7c fd ff ff    	mov    DWORD PTR [rbp-0x284],edx
  6da5ce:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da5d5:	8b 95 7c fd ff ff    	mov    edx,DWORD PTR [rbp-0x284]
  6da5db:	89 50 0c             	mov    DWORD PTR [rax+0xc],edx
  6da5de:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da5e5:	8b 95 7c fd ff ff    	mov    edx,DWORD PTR [rbp-0x284]
  6da5eb:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
  6da5ee:	8b 95 7c fd ff ff    	mov    edx,DWORD PTR [rbp-0x284]
  6da5f4:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  6da5fb:	48 8d 35 69 54 cf 00 	lea    rsi,[rip+0xcf5469]        # 13cfa6b <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde0b>
  6da602:	48 89 c7             	mov    rdi,rax
  6da605:	b8 00 00 00 00       	mov    eax,0x0
  6da60a:	e8 a9 19 d7 ff       	call   44bfb8 <sprintf@plt>
  6da60f:	48 8b 85 80 fd ff ff 	mov    rax,QWORD PTR [rbp-0x280]
  6da616:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6da619:	48 83 c0 48          	add    rax,0x48
  6da61d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6da620:	48 8d 8d 40 ff ff ff 	lea    rcx,[rbp-0xc0]
  6da627:	48 8d 95 a0 fe ff ff 	lea    rdx,[rbp-0x160]
  6da62e:	48 8b 9d 80 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x280]
  6da635:	41 b9 50 00 00 00    	mov    r9d,0x50
  6da63b:	49 89 c8             	mov    r8,rcx
  6da63e:	48 8d 0d eb 53 cf 00 	lea    rcx,[rip+0xcf53eb]        # 13cfa30 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xddd0>
  6da645:	48 8d 35 22 54 cf 00 	lea    rsi,[rip+0xcf5422]        # 13cfa6e <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde0e>
  6da64c:	48 89 df             	mov    rdi,rbx
  6da64f:	ff d0                	call   rax
  6da651:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  6da658:	48 8d 35 14 54 cf 00 	lea    rsi,[rip+0xcf5414]        # 13cfa73 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde13>
  6da65f:	48 89 c7             	mov    rdi,rax
  6da662:	e8 a1 12 d7 ff       	call   44b908 <strcat@plt>
  6da667:	48 8b 85 80 fd ff ff 	mov    rax,QWORD PTR [rbp-0x280]
  6da66e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6da671:	48 83 c0 50          	add    rax,0x50
  6da675:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6da678:	48 8b 95 88 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x278]
  6da67f:	48 8d 8a d0 0a 00 00 	lea    rcx,[rdx+0xad0]
  6da686:	48 8d 95 a0 fe ff ff 	lea    rdx,[rbp-0x160]
  6da68d:	48 8b 9d 80 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x280]
  6da694:	49 89 c8             	mov    r8,rcx
  6da697:	b9 00 00 00 00       	mov    ecx,0x0
  6da69c:	48 8d 35 cb 53 cf 00 	lea    rsi,[rip+0xcf53cb]        # 13cfa6e <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde0e>
  6da6a3:	48 89 df             	mov    rdi,rbx
  6da6a6:	ff d0                	call   rax
  6da6a8:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  6da6af:	48 8d 85 f0 fe ff ff 	lea    rax,[rbp-0x110]
  6da6b6:	48 8d 35 bc 53 cf 00 	lea    rsi,[rip+0xcf53bc]        # 13cfa79 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde19>
  6da6bd:	48 89 c7             	mov    rdi,rax
  6da6c0:	b8 00 00 00 00       	mov    eax,0x0
  6da6c5:	e8 ee 18 d7 ff       	call   44bfb8 <sprintf@plt>
  6da6ca:	48 8d 85 f0 fe ff ff 	lea    rax,[rbp-0x110]
  6da6d1:	ba 00 00 00 00       	mov    edx,0x0
  6da6d6:	be 00 00 00 00       	mov    esi,0x0
  6da6db:	48 89 c7             	mov    rdi,rax
  6da6de:	e8 45 c4 87 00       	call   f56b28 <_ZN17KStateChessConfigD1Ev@@Base+0x2c62>
  6da6e3:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  6da6e7:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  6da6ec:	75 31                	jne    6da71f <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10415>
  6da6ee:	48 8d 85 f0 fe ff ff 	lea    rax,[rbp-0x110]
  6da6f5:	48 89 c1             	mov    rcx,rax
  6da6f8:	48 8d 15 a2 6d cf 00 	lea    rdx,[rip+0xcf6da2]        # 13d14a1 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xf841>
  6da6ff:	48 8d 35 80 53 cf 00 	lea    rsi,[rip+0xcf5380]        # 13cfa86 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde26>
  6da706:	bf 03 00 00 01       	mov    edi,0x1000003
  6da70b:	b8 00 00 00 00       	mov    eax,0x0
  6da710:	e8 87 5b 88 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6da715:	b8 00 00 00 00       	mov    eax,0x0
  6da71a:	e9 6a 06 00 00       	jmp    6dad89 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10a7f>
  6da71f:	8b 95 7c fd ff ff    	mov    edx,DWORD PTR [rbp-0x284]
  6da725:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  6da72c:	48 8d 35 6c 53 cf 00 	lea    rsi,[rip+0xcf536c]        # 13cfa9f <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde3f>
  6da733:	48 89 c7             	mov    rdi,rax
  6da736:	b8 00 00 00 00       	mov    eax,0x0
  6da73b:	e8 78 18 d7 ff       	call   44bfb8 <sprintf@plt>
  6da740:	48 8b 85 80 fd ff ff 	mov    rax,QWORD PTR [rbp-0x280]
  6da747:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6da74a:	48 83 c0 48          	add    rax,0x48
  6da74e:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6da751:	48 8b 95 88 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x278]
  6da758:	48 8d 8a 38 0b 00 00 	lea    rcx,[rdx+0xb38]
  6da75f:	48 8d 95 a0 fe ff ff 	lea    rdx,[rbp-0x160]
  6da766:	48 8b 9d 80 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x280]
  6da76d:	41 b9 04 01 00 00    	mov    r9d,0x104
  6da773:	49 89 c8             	mov    r8,rcx
  6da776:	48 8d 0d b3 52 cf 00 	lea    rcx,[rip+0xcf52b3]        # 13cfa30 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xddd0>
  6da77d:	48 8d 35 ea 52 cf 00 	lea    rsi,[rip+0xcf52ea]        # 13cfa6e <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde0e>
  6da784:	48 89 df             	mov    rdi,rbx
  6da787:	ff d0                	call   rax
  6da789:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6da78d:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6da790:	48 83 c0 50          	add    rax,0x50
  6da794:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6da797:	48 8d 55 ac          	lea    rdx,[rbp-0x54]
  6da79b:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  6da79f:	49 89 d0             	mov    r8,rdx
  6da7a2:	b9 00 00 00 00       	mov    ecx,0x0
  6da7a7:	48 8d 15 fc 52 cf 00 	lea    rdx,[rip+0xcf52fc]        # 13cfaaa <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde4a>
  6da7ae:	48 8d 35 fe 52 cf 00 	lea    rsi,[rip+0xcf52fe]        # 13cfab3 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde53>
  6da7b5:	48 89 df             	mov    rdi,rbx
  6da7b8:	ff d0                	call   rax
  6da7ba:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  6da7bd:	85 c0                	test   eax,eax
  6da7bf:	75 64                	jne    6da825 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1051b>
  6da7c1:	bf 64 00 00 00       	mov    edi,0x64
  6da7c6:	e8 35 a8 c7 00       	call   1355000 <_Znam@@Base>
  6da7cb:	48 89 c3             	mov    rbx,rax
  6da7ce:	48 89 d8             	mov    rax,rbx
  6da7d1:	48 89 c7             	mov    rdi,rax
  6da7d4:	e8 d7 f1 1e 00       	call   8c99b0 <_ZNSt3mapISsP12KLua_FuncLibSt4lessISsESaISt4pairIKSsS1_EEED1Ev@@Base+0x1eb88>
  6da7d9:	eb 1c                	jmp    6da7f7 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x104ed>
  6da7db:	41 89 d4             	mov    r12d,edx
  6da7de:	49 89 c5             	mov    r13,rax
  6da7e1:	48 89 df             	mov    rdi,rbx
  6da7e4:	e8 d7 9b c7 00       	call   13543c0 <_ZdaPv@@Base>
  6da7e9:	4c 89 e8             	mov    rax,r13
  6da7ec:	49 63 d4             	movsxd rdx,r12d
  6da7ef:	48 89 c7             	mov    rdi,rax
  6da7f2:	e8 31 10 d7 ff       	call   44b828 <_Unwind_Resume@plt>
  6da7f7:	48 89 da             	mov    rdx,rbx
  6da7fa:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da801:	48 89 90 c8 0a 00 00 	mov    QWORD PTR [rax+0xac8],rdx
  6da808:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da80f:	48 8b 80 c8 0a 00 00 	mov    rax,QWORD PTR [rax+0xac8]
  6da816:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6da81a:	48 89 d6             	mov    rsi,rdx
  6da81d:	48 89 c7             	mov    rdi,rax
  6da820:	e8 0d f2 1e 00       	call   8c9a32 <_ZNSt3mapISsP12KLua_FuncLibSt4lessISsESaISt4pairIKSsS1_EEED1Ev@@Base+0x1ec0a>
  6da825:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6da829:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6da82c:	48 83 e8 80          	sub    rax,0xffffffffffffff80
  6da830:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6da833:	48 8d 55 90          	lea    rdx,[rbp-0x70]
  6da837:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  6da83b:	41 b8 04 00 00 00    	mov    r8d,0x4
  6da841:	48 89 d1             	mov    rcx,rdx
  6da844:	48 8d 15 6d 52 cf 00 	lea    rdx,[rip+0xcf526d]        # 13cfab8 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde58>
  6da84b:	48 8d 35 61 52 cf 00 	lea    rsi,[rip+0xcf5261]        # 13cfab3 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde53>
  6da852:	48 89 df             	mov    rdi,rbx
  6da855:	ff d0                	call   rax
  6da857:	8b 55 90             	mov    edx,DWORD PTR [rbp-0x70]
  6da85a:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da861:	89 50 2c             	mov    DWORD PTR [rax+0x2c],edx
  6da864:	8b 55 94             	mov    edx,DWORD PTR [rbp-0x6c]
  6da867:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da86e:	89 50 30             	mov    DWORD PTR [rax+0x30],edx
  6da871:	8b 55 98             	mov    edx,DWORD PTR [rbp-0x68]
  6da874:	8b 45 90             	mov    eax,DWORD PTR [rbp-0x70]
  6da877:	89 d1                	mov    ecx,edx
  6da879:	29 c1                	sub    ecx,eax
  6da87b:	89 c8                	mov    eax,ecx
  6da87d:	8d 50 01             	lea    edx,[rax+0x1]
  6da880:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da887:	89 50 20             	mov    DWORD PTR [rax+0x20],edx
  6da88a:	8b 55 9c             	mov    edx,DWORD PTR [rbp-0x64]
  6da88d:	8b 45 94             	mov    eax,DWORD PTR [rbp-0x6c]
  6da890:	89 d1                	mov    ecx,edx
  6da892:	29 c1                	sub    ecx,eax
  6da894:	89 c8                	mov    eax,ecx
  6da896:	8d 50 01             	lea    edx,[rax+0x1]
  6da899:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da8a0:	89 50 24             	mov    DWORD PTR [rax+0x24],edx
  6da8a3:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da8aa:	8b 50 20             	mov    edx,DWORD PTR [rax+0x20]
  6da8ad:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da8b4:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6da8b7:	0f af d0             	imul   edx,eax
  6da8ba:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da8c1:	89 50 28             	mov    DWORD PTR [rax+0x28],edx
  6da8c4:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da8cb:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  6da8ce:	85 c0                	test   eax,eax
  6da8d0:	7e 1c                	jle    6da8ee <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x105e4>
  6da8d2:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da8d9:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6da8dc:	85 c0                	test   eax,eax
  6da8de:	7e 0e                	jle    6da8ee <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x105e4>
  6da8e0:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da8e7:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6da8ea:	85 c0                	test   eax,eax
  6da8ec:	7f 0a                	jg     6da8f8 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x105ee>
  6da8ee:	b8 00 00 00 00       	mov    eax,0x0
  6da8f3:	e9 91 04 00 00       	jmp    6dad89 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10a7f>
  6da8f8:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da8ff:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  6da902:	48 63 d8             	movsxd rbx,eax
  6da905:	48 89 d8             	mov    rax,rbx
  6da908:	48 c1 e0 04          	shl    rax,0x4
  6da90c:	48 89 c2             	mov    rdx,rax
  6da90f:	48 c1 e2 06          	shl    rdx,0x6
  6da913:	48 29 c2             	sub    rdx,rax
  6da916:	48 8d 04 1a          	lea    rax,[rdx+rbx*1]
  6da91a:	48 83 c0 01          	add    rax,0x1
  6da91e:	48 c1 e0 03          	shl    rax,0x3
  6da922:	48 89 c7             	mov    rdi,rax
  6da925:	e8 d6 a6 c7 00       	call   1355000 <_Znam@@Base>
  6da92a:	49 89 c4             	mov    r12,rax
  6da92d:	4c 89 e0             	mov    rax,r12
  6da930:	48 89 18             	mov    QWORD PTR [rax],rbx
  6da933:	4c 89 e0             	mov    rax,r12
  6da936:	4c 8d 68 08          	lea    r13,[rax+0x8]
  6da93a:	4d 89 ef             	mov    r15,r13
  6da93d:	48 8d 43 ff          	lea    rax,[rbx-0x1]
  6da941:	49 89 c6             	mov    r14,rax
  6da944:	eb 13                	jmp    6da959 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1064f>
  6da946:	4c 89 ff             	mov    rdi,r15
  6da949:	e8 ae 32 ff ff       	call   6cdbfc <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x38f2>
  6da94e:	49 81 c7 88 1f 00 00 	add    r15,0x1f88
  6da955:	49 83 ee 01          	sub    r14,0x1
  6da959:	49 83 fe ff          	cmp    r14,0xffffffffffffffff
  6da95d:	0f 95 c0             	setne  al
  6da960:	84 c0                	test   al,al
  6da962:	75 e2                	jne    6da946 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1063c>
  6da964:	eb 5d                	jmp    6da9c3 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x106b9>
  6da966:	41 89 d7             	mov    r15d,edx
  6da969:	48 89 85 70 fd ff ff 	mov    QWORD PTR [rbp-0x290],rax
  6da970:	4d 85 ed             	test   r13,r13
  6da973:	74 29                	je     6da99e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10694>
  6da975:	48 8d 43 ff          	lea    rax,[rbx-0x1]
  6da979:	4c 29 f0             	sub    rax,r14
  6da97c:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6da983:	49 8d 5c 05 00       	lea    rbx,[r13+rax*1+0x0]
  6da988:	4c 39 eb             	cmp    rbx,r13
  6da98b:	74 11                	je     6da99e <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10694>
  6da98d:	48 81 eb 88 1f 00 00 	sub    rbx,0x1f88
  6da994:	48 89 df             	mov    rdi,rbx
  6da997:	e8 d8 9b 00 00       	call   6e4574 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1a26a>
  6da99c:	eb ea                	jmp    6da988 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1067e>
  6da99e:	48 8b 85 70 fd ff ff 	mov    rax,QWORD PTR [rbp-0x290]
  6da9a5:	49 63 d7             	movsxd rdx,r15d
  6da9a8:	89 d3                	mov    ebx,edx
  6da9aa:	49 89 c5             	mov    r13,rax
  6da9ad:	4c 89 e7             	mov    rdi,r12
  6da9b0:	e8 0b 9a c7 00       	call   13543c0 <_ZdaPv@@Base>
  6da9b5:	4c 89 e8             	mov    rax,r13
  6da9b8:	48 63 d3             	movsxd rdx,ebx
  6da9bb:	48 89 c7             	mov    rdi,rax
  6da9be:	e8 65 0e d7 ff       	call   44b828 <_Unwind_Resume@plt>
  6da9c3:	4c 89 e0             	mov    rax,r12
  6da9c6:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6da9ca:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6da9d1:	48 89 50 18          	mov    QWORD PTR [rax+0x18],rdx
  6da9d5:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  6da9dc:	48 8d 85 90 fd ff ff 	lea    rax,[rbp-0x270]
  6da9e3:	48 8d 35 d3 50 cf 00 	lea    rsi,[rip+0xcf50d3]        # 13cfabd <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde5d>
  6da9ea:	48 89 c7             	mov    rdi,rax
  6da9ed:	b8 00 00 00 00       	mov    eax,0x0
  6da9f2:	e8 c1 15 d7 ff       	call   44bfb8 <sprintf@plt>
  6da9f7:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  6da9fe:	e9 24 02 00 00       	jmp    6dac27 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1091d>
  6daa03:	c7 45 b8 00 00 00 00 	mov    DWORD PTR [rbp-0x48],0x0
  6daa0a:	e9 fc 01 00 00       	jmp    6dac0b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10901>
  6daa0f:	48 8d 85 90 fd ff ff 	lea    rax,[rbp-0x270]
  6daa16:	48 89 c7             	mov    rdi,rax
  6daa19:	e8 85 b5 87 00       	call   f55fa3 <_ZN17KStateChessConfigD1Ev@@Base+0x20dd>
  6daa1e:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6daa25:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6daa28:	0f af 45 bc          	imul   eax,DWORD PTR [rbp-0x44]
  6daa2c:	03 45 b8             	add    eax,DWORD PTR [rbp-0x48]
  6daa2f:	89 45 c0             	mov    DWORD PTR [rbp-0x40],eax
  6daa32:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6daa39:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  6daa3c:	89 c2                	mov    edx,eax
  6daa3e:	03 55 bc             	add    edx,DWORD PTR [rbp-0x44]
  6daa41:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6daa48:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6daa4b:	03 45 b8             	add    eax,DWORD PTR [rbp-0x48]
  6daa4e:	48 8b 8d 88 fd ff ff 	mov    rcx,QWORD PTR [rbp-0x278]
  6daa55:	48 8b 59 18          	mov    rbx,QWORD PTR [rcx+0x18]
  6daa59:	8b 4d c0             	mov    ecx,DWORD PTR [rbp-0x40]
  6daa5c:	48 63 c9             	movsxd rcx,ecx
  6daa5f:	48 69 c9 88 1f 00 00 	imul   rcx,rcx,0x1f88
  6daa66:	48 8d 0c 0b          	lea    rcx,[rbx+rcx*1]
  6daa6a:	89 c6                	mov    esi,eax
  6daa6c:	48 89 cf             	mov    rdi,rcx
  6daa6f:	e8 8c 33 ff ff       	call   6cde00 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x3af6>
  6daa74:	85 c0                	test   eax,eax
  6daa76:	0f 95 c0             	setne  al
  6daa79:	84 c0                	test   al,al
  6daa7b:	74 42                	je     6daabf <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x107b5>
  6daa7d:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6daa84:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6daa88:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6daa8b:	48 98                	cdqe
  6daa8d:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6daa94:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6daa98:	48 89 c7             	mov    rdi,rax
  6daa9b:	e8 d4 32 ff ff       	call   6cdd74 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x3a6a>
  6daaa0:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6daaa7:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6daaab:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6daaae:	48 98                	cdqe
  6daab0:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6daab7:	48 01 c2             	add    rdx,rax
  6daaba:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6daabd:	89 02                	mov    DWORD PTR [rdx],eax
  6daabf:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  6daac6:	e9 2d 01 00 00       	jmp    6dabf8 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x108ee>
  6daacb:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6daad2:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6daad6:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6daad9:	48 98                	cdqe
  6daadb:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6daae2:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6daae6:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6daae9:	48 63 d2             	movsxd rdx,edx
  6daaec:	48 83 c2 50          	add    rdx,0x50
  6daaf0:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6daaf4:	89 c2                	mov    edx,eax
  6daaf6:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6daafd:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6dab00:	89 d1                	mov    ecx,edx
  6dab02:	66 29 c1             	sub    cx,ax
  6dab05:	89 c8                	mov    eax,ecx
  6dab07:	66 89 45 c8          	mov    WORD PTR [rbp-0x38],ax
  6dab0b:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dab12:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6dab16:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6dab19:	48 98                	cdqe
  6dab1b:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6dab22:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6dab26:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6dab29:	48 63 d2             	movsxd rdx,edx
  6dab2c:	48 83 c2 50          	add    rdx,0x50
  6dab30:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  6dab34:	c1 e8 10             	shr    eax,0x10
  6dab37:	89 c2                	mov    edx,eax
  6dab39:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dab40:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  6dab43:	89 d1                	mov    ecx,edx
  6dab45:	66 29 c1             	sub    cx,ax
  6dab48:	89 c8                	mov    eax,ecx
  6dab4a:	66 89 45 ca          	mov    WORD PTR [rbp-0x36],ax
  6dab4e:	66 83 7d c8 00       	cmp    WORD PTR [rbp-0x38],0x0
  6dab53:	78 2b                	js     6dab80 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10876>
  6dab55:	66 83 7d ca 00       	cmp    WORD PTR [rbp-0x36],0x0
  6dab5a:	78 24                	js     6dab80 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10876>
  6dab5c:	0f bf 55 c8          	movsx  edx,WORD PTR [rbp-0x38]
  6dab60:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dab67:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6dab6a:	39 c2                	cmp    edx,eax
  6dab6c:	7d 12                	jge    6dab80 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10876>
  6dab6e:	0f bf 55 ca          	movsx  edx,WORD PTR [rbp-0x36]
  6dab72:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dab79:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6dab7c:	39 c2                	cmp    edx,eax
  6dab7e:	7c 2f                	jl     6dabaf <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x108a5>
  6dab80:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dab87:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6dab8b:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6dab8e:	48 98                	cdqe
  6dab90:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6dab97:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  6dab9b:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  6dab9e:	48 63 d2             	movsxd rdx,edx
  6daba1:	48 83 c2 48          	add    rdx,0x48
  6daba5:	c7 44 90 08 ff ff ff 	mov    DWORD PTR [rax+rdx*4+0x8],0xffffffff
  6dabac:	ff 
  6dabad:	eb 45                	jmp    6dabf4 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x108ea>
  6dabaf:	0f bf 55 ca          	movsx  edx,WORD PTR [rbp-0x36]
  6dabb3:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dabba:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6dabbd:	0f af d0             	imul   edx,eax
  6dabc0:	0f bf 45 c8          	movsx  eax,WORD PTR [rbp-0x38]
  6dabc4:	8d 04 02             	lea    eax,[rdx+rax*1]
  6dabc7:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  6dabca:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dabd1:	48 8b 50 18          	mov    rdx,QWORD PTR [rax+0x18]
  6dabd5:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  6dabd8:	48 98                	cdqe
  6dabda:	48 69 c0 88 1f 00 00 	imul   rax,rax,0x1f88
  6dabe1:	48 01 c2             	add    rdx,rax
  6dabe4:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  6dabe7:	48 98                	cdqe
  6dabe9:	48 8d 48 48          	lea    rcx,[rax+0x48]
  6dabed:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  6dabf0:	89 44 8a 08          	mov    DWORD PTR [rdx+rcx*4+0x8],eax
  6dabf4:	83 45 c4 01          	add    DWORD PTR [rbp-0x3c],0x1
  6dabf8:	83 7d c4 07          	cmp    DWORD PTR [rbp-0x3c],0x7
  6dabfc:	0f 9e c0             	setle  al
  6dabff:	84 c0                	test   al,al
  6dac01:	0f 85 c4 fe ff ff    	jne    6daacb <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x107c1>
  6dac07:	83 45 b8 01          	add    DWORD PTR [rbp-0x48],0x1
  6dac0b:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dac12:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6dac15:	3b 45 b8             	cmp    eax,DWORD PTR [rbp-0x48]
  6dac18:	0f 9f c0             	setg   al
  6dac1b:	84 c0                	test   al,al
  6dac1d:	0f 85 ec fd ff ff    	jne    6daa0f <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10705>
  6dac23:	83 45 bc 01          	add    DWORD PTR [rbp-0x44],0x1
  6dac27:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dac2e:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6dac31:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  6dac34:	0f 9f c0             	setg   al
  6dac37:	84 c0                	test   al,al
  6dac39:	0f 85 c4 fd ff ff    	jne    6daa03 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x106f9>
  6dac3f:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  6dac46:	48 8d 85 90 fd ff ff 	lea    rax,[rbp-0x270]
  6dac4d:	48 8d 35 69 4e cf 00 	lea    rsi,[rip+0xcf4e69]        # 13cfabd <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde5d>
  6dac54:	48 89 c7             	mov    rdi,rax
  6dac57:	b8 00 00 00 00       	mov    eax,0x0
  6dac5c:	e8 57 13 d7 ff       	call   44bfb8 <sprintf@plt>
  6dac61:	c7 45 bc 00 00 00 00 	mov    DWORD PTR [rbp-0x44],0x0
  6dac68:	e9 94 00 00 00       	jmp    6dad01 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x109f7>
  6dac6d:	c7 45 b8 00 00 00 00 	mov    DWORD PTR [rbp-0x48],0x0
  6dac74:	eb 6f                	jmp    6dace5 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x109db>
  6dac76:	48 8d 85 90 fd ff ff 	lea    rax,[rbp-0x270]
  6dac7d:	48 89 c7             	mov    rdi,rax
  6dac80:	e8 1e b3 87 00       	call   f55fa3 <_ZN17KStateChessConfigD1Ev@@Base+0x20dd>
  6dac85:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dac8c:	8b 40 30             	mov    eax,DWORD PTR [rax+0x30]
  6dac8f:	89 c1                	mov    ecx,eax
  6dac91:	03 4d bc             	add    ecx,DWORD PTR [rbp-0x44]
  6dac94:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dac9b:	8b 40 2c             	mov    eax,DWORD PTR [rax+0x2c]
  6dac9e:	89 c2                	mov    edx,eax
  6daca0:	03 55 b8             	add    edx,DWORD PTR [rbp-0x48]
  6daca3:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dacaa:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6dacad:	48 8b 9d 88 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x278]
  6dacb4:	48 8b 73 18          	mov    rsi,QWORD PTR [rbx+0x18]
  6dacb8:	48 8b 9d 88 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x278]
  6dacbf:	8b 5b 20             	mov    ebx,DWORD PTR [rbx+0x20]
  6dacc2:	0f af 5d bc          	imul   ebx,DWORD PTR [rbp-0x44]
  6dacc6:	03 5d b8             	add    ebx,DWORD PTR [rbp-0x48]
  6dacc9:	48 63 db             	movsxd rbx,ebx
  6daccc:	48 69 db 88 1f 00 00 	imul   rbx,rbx,0x1f88
  6dacd3:	48 8d 1c 1e          	lea    rbx,[rsi+rbx*1]
  6dacd7:	89 c6                	mov    esi,eax
  6dacd9:	48 89 df             	mov    rdi,rbx
  6dacdc:	e8 63 32 ff ff       	call   6cdf44 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x3c3a>
  6dace1:	83 45 b8 01          	add    DWORD PTR [rbp-0x48],0x1
  6dace5:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dacec:	8b 40 20             	mov    eax,DWORD PTR [rax+0x20]
  6dacef:	3b 45 b8             	cmp    eax,DWORD PTR [rbp-0x48]
  6dacf2:	0f 9f c0             	setg   al
  6dacf5:	84 c0                	test   al,al
  6dacf7:	0f 85 79 ff ff ff    	jne    6dac76 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x1096c>
  6dacfd:	83 45 bc 01          	add    DWORD PTR [rbp-0x44],0x1
  6dad01:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dad08:	8b 40 24             	mov    eax,DWORD PTR [rax+0x24]
  6dad0b:	3b 45 bc             	cmp    eax,DWORD PTR [rbp-0x44]
  6dad0e:	0f 9f c0             	setg   al
  6dad11:	84 c0                	test   al,al
  6dad13:	0f 85 54 ff ff ff    	jne    6dac6d <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10963>
  6dad19:	8b 95 7c fd ff ff    	mov    edx,DWORD PTR [rbp-0x284]
  6dad1f:	48 8b 8d 80 fd ff ff 	mov    rcx,QWORD PTR [rbp-0x280]
  6dad26:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dad2d:	48 89 ce             	mov    rsi,rcx
  6dad30:	48 89 c7             	mov    rdi,rax
  6dad33:	e8 8a 08 00 00       	call   6db5c2 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x112b8>
  6dad38:	85 c0                	test   eax,eax
  6dad3a:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dad41:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  6dad44:	89 c6                	mov    esi,eax
  6dad46:	48 8b 05 7b 37 7b 01 	mov    rax,QWORD PTR [rip+0x17b377b]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6dad4d:	48 8d b8 40 0c 17 00 	lea    rdi,[rax+0x170c40]
  6dad54:	e8 8f 73 18 00       	call   8620e8 <_ZN12CTongProcess18c2sTotemBtnClickedEiPhi@@Base+0x28eae>
  6dad59:	48 8b 95 88 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x278]
  6dad60:	89 82 00 0b 00 00    	mov    DWORD PTR [rdx+0xb00],eax
  6dad66:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  6dad6b:	74 17                	je     6dad84 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10a7a>
  6dad6d:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6dad71:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dad74:	48 83 c0 10          	add    rax,0x10
  6dad78:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dad7b:	48 8b 55 b0          	mov    rdx,QWORD PTR [rbp-0x50]
  6dad7f:	48 89 d7             	mov    rdi,rdx
  6dad82:	ff d0                	call   rax
  6dad84:	b8 01 00 00 00       	mov    eax,0x1
  6dad89:	48 81 c4 68 02 00 00 	add    rsp,0x268
  6dad90:	5b                   	pop    rbx
  6dad91:	41 5c                	pop    r12
  6dad93:	41 5d                	pop    r13
  6dad95:	41 5e                	pop    r14
  6dad97:	41 5f                	pop    r15
  6dad99:	c9                   	leave
  6dad9a:	c3                   	ret
  6dad9b:	90                   	nop
  6dad9c:	55                   	push   rbp
  6dad9d:	48 89 e5             	mov    rbp,rsp
  6dada0:	41 57                	push   r15
  6dada2:	41 56                	push   r14
  6dada4:	41 55                	push   r13
  6dada6:	41 54                	push   r12
  6dada8:	53                   	push   rbx
  6dada9:	48 81 ec 68 02 00 00 	sub    rsp,0x268
  6dadb0:	48 89 bd 88 fd ff ff 	mov    QWORD PTR [rbp-0x278],rdi
  6dadb7:	48 89 b5 80 fd ff ff 	mov    QWORD PTR [rbp-0x280],rsi
  6dadbe:	89 95 7c fd ff ff    	mov    DWORD PTR [rbp-0x284],edx
  6dadc4:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dadcb:	8b 40 0c             	mov    eax,DWORD PTR [rax+0xc]
  6dadce:	85 c0                	test   eax,eax
  6dadd0:	75 18                	jne    6dadea <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10ae0>
  6dadd2:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dadd9:	c7 40 0c ff ff ff ff 	mov    DWORD PTR [rax+0xc],0xffffffff
  6dade0:	b8 00 00 00 00       	mov    eax,0x0
  6dade5:	e9 c5 07 00 00       	jmp    6db5af <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x112a5>
  6dadea:	48 8b 85 88 fd ff ff 	mov    rax,QWORD PTR [rbp-0x278]
  6dadf1:	8b 95 7c fd ff ff    	mov    edx,DWORD PTR [rbp-0x284]
  6dadf7:	89 50 10             	mov    DWORD PTR [rax+0x10],edx
  6dadfa:	8b 95 7c fd ff ff    	mov    edx,DWORD PTR [rbp-0x284]
  6dae00:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  6dae07:	48 8d 35 5d 4c cf 00 	lea    rsi,[rip+0xcf4c5d]        # 13cfa6b <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde0b>
  6dae0e:	48 89 c7             	mov    rdi,rax
  6dae11:	b8 00 00 00 00       	mov    eax,0x0
  6dae16:	e8 9d 11 d7 ff       	call   44bfb8 <sprintf@plt>
  6dae1b:	48 8b 85 80 fd ff ff 	mov    rax,QWORD PTR [rbp-0x280]
  6dae22:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dae25:	48 83 c0 48          	add    rax,0x48
  6dae29:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dae2c:	48 8d 8d 40 ff ff ff 	lea    rcx,[rbp-0xc0]
  6dae33:	48 8d 95 a0 fe ff ff 	lea    rdx,[rbp-0x160]
  6dae3a:	48 8b 9d 80 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x280]
  6dae41:	41 b9 50 00 00 00    	mov    r9d,0x50
  6dae47:	49 89 c8             	mov    r8,rcx
  6dae4a:	48 8d 0d df 4b cf 00 	lea    rcx,[rip+0xcf4bdf]        # 13cfa30 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xddd0>
  6dae51:	48 8d 35 16 4c cf 00 	lea    rsi,[rip+0xcf4c16]        # 13cfa6e <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde0e>
  6dae58:	48 89 df             	mov    rdi,rbx
  6dae5b:	ff d0                	call   rax
  6dae5d:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  6dae64:	48 8d 35 08 4c cf 00 	lea    rsi,[rip+0xcf4c08]        # 13cfa73 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde13>
  6dae6b:	48 89 c7             	mov    rdi,rax
  6dae6e:	e8 95 0a d7 ff       	call   44b908 <strcat@plt>
  6dae73:	48 8b 85 80 fd ff ff 	mov    rax,QWORD PTR [rbp-0x280]
  6dae7a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dae7d:	48 83 c0 50          	add    rax,0x50
  6dae81:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dae84:	48 8b 95 88 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x278]
  6dae8b:	48 8d 8a d0 0a 00 00 	lea    rcx,[rdx+0xad0]
  6dae92:	48 8d 95 a0 fe ff ff 	lea    rdx,[rbp-0x160]
  6dae99:	48 8b 9d 80 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x280]
  6daea0:	49 89 c8             	mov    r8,rcx
  6daea3:	b9 00 00 00 00       	mov    ecx,0x0
  6daea8:	48 8d 35 bf 4b cf 00 	lea    rsi,[rip+0xcf4bbf]        # 13cfa6e <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde0e>
  6daeaf:	48 89 df             	mov    rdi,rbx
  6daeb2:	ff d0                	call   rax
  6daeb4:	48 8d 95 40 ff ff ff 	lea    rdx,[rbp-0xc0]
  6daebb:	48 8d 85 f0 fe ff ff 	lea    rax,[rbp-0x110]
  6daec2:	48 8d 35 b0 4b cf 00 	lea    rsi,[rip+0xcf4bb0]        # 13cfa79 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde19>
  6daec9:	48 89 c7             	mov    rdi,rax
  6daecc:	b8 00 00 00 00       	mov    eax,0x0
  6daed1:	e8 e2 10 d7 ff       	call   44bfb8 <sprintf@plt>
  6daed6:	48 8d 85 f0 fe ff ff 	lea    rax,[rbp-0x110]
  6daedd:	ba 00 00 00 00       	mov    edx,0x0
  6daee2:	be 00 00 00 00       	mov    esi,0x0
  6daee7:	48 89 c7             	mov    rdi,rax
  6daeea:	e8 39 bc 87 00       	call   f56b28 <_ZN17KStateChessConfigD1Ev@@Base+0x2c62>
  6daeef:	48 89 45 b0          	mov    QWORD PTR [rbp-0x50],rax
  6daef3:	48 83 7d b0 00       	cmp    QWORD PTR [rbp-0x50],0x0
  6daef8:	75 31                	jne    6daf2b <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10c21>
  6daefa:	48 8d 85 f0 fe ff ff 	lea    rax,[rbp-0x110]
  6daf01:	48 89 c1             	mov    rcx,rax
  6daf04:	48 8d 15 87 65 cf 00 	lea    rdx,[rip+0xcf6587]        # 13d1492 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xf832>
  6daf0b:	48 8d 35 74 4b cf 00 	lea    rsi,[rip+0xcf4b74]        # 13cfa86 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde26>
  6daf12:	bf 03 00 00 01       	mov    edi,0x1000003
  6daf17:	b8 00 00 00 00       	mov    eax,0x0
  6daf1c:	e8 7b 53 88 00       	call   f6029c <_ZN8KLogFileD1Ev@@Base+0x10fc>
  6daf21:	b8 00 00 00 00       	mov    eax,0x0
  6daf26:	e9 84 06 00 00       	jmp    6db5af <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x112a5>
  6daf2b:	8b 95 7c fd ff ff    	mov    edx,DWORD PTR [rbp-0x284]
  6daf31:	48 8d 85 a0 fe ff ff 	lea    rax,[rbp-0x160]
  6daf38:	48 8d 35 60 4b cf 00 	lea    rsi,[rip+0xcf4b60]        # 13cfa9f <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde3f>
  6daf3f:	48 89 c7             	mov    rdi,rax
  6daf42:	b8 00 00 00 00       	mov    eax,0x0
  6daf47:	e8 6c 10 d7 ff       	call   44bfb8 <sprintf@plt>
  6daf4c:	48 8b 85 80 fd ff ff 	mov    rax,QWORD PTR [rbp-0x280]
  6daf53:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6daf56:	48 83 c0 48          	add    rax,0x48
  6daf5a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6daf5d:	48 8b 95 88 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x278]
  6daf64:	48 8d 8a 38 0b 00 00 	lea    rcx,[rdx+0xb38]
  6daf6b:	48 8d 95 a0 fe ff ff 	lea    rdx,[rbp-0x160]
  6daf72:	48 8b 9d 80 fd ff ff 	mov    rbx,QWORD PTR [rbp-0x280]
  6daf79:	41 b9 04 01 00 00    	mov    r9d,0x104
  6daf7f:	49 89 c8             	mov    r8,rcx
  6daf82:	48 8d 0d a7 4a cf 00 	lea    rcx,[rip+0xcf4aa7]        # 13cfa30 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xddd0>
  6daf89:	48 8d 35 de 4a cf 00 	lea    rsi,[rip+0xcf4ade]        # 13cfa6e <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde0e>
  6daf90:	48 89 df             	mov    rdi,rbx
  6daf93:	ff d0                	call   rax
  6daf95:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  6daf99:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6daf9c:	48 83 c0 50          	add    rax,0x50
  6dafa0:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6dafa3:	48 8d 55 ac          	lea    rdx,[rbp-0x54]
  6dafa7:	48 8b 5d b0          	mov    rbx,QWORD PTR [rbp-0x50]
  6dafab:	49 89 d0             	mov    r8,rdx
  6dafae:	b9 00 00 00 00       	mov    ecx,0x0
  6dafb3:	48 8d 15 f0 4a cf 00 	lea    rdx,[rip+0xcf4af0]        # 13cfaaa <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde4a>
  6dafba:	48 8d 35 f2 4a cf 00 	lea    rsi,[rip+0xcf4af2]        # 13cfab3 <_ZN13KSkillManager45ms_szSkillProcessScriptCallbackEventFunctionsE@@Base+0xde53>
  6dafc1:	48 89 df             	mov    rdi,rbx
  6dafc4:	ff d0                	call   rax
  6dafc6:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  6dafc9:	85 c0                	test   eax,eax
  6dafcb:	75 64                	jne    6db031 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10d27>
  6dafcd:	bf 64 00 00 00       	mov    edi,0x64
  6dafd2:	e8 29 a0 c7 00       	call   1355000 <_Znam@@Base>
  6dafd7:	48 89 c3             	mov    rbx,rax
  6dafda:	48 89 d8             	mov    rax,rbx
  6dafdd:	48 89 c7             	mov    rdi,rax
  6dafe0:	e8 cb e9 1e 00       	call   8c99b0 <_ZNSt3mapISsP12KLua_FuncLibSt4lessISsESaISt4pairIKSsS1_EEED1Ev@@Base+0x1eb88>
  6dafe5:	eb 1c                	jmp    6db003 <_ZNSt3mapISsiSt4lessISsESaISt4pairIKSsiEEED1Ev@@Base+0x10cf9>
  6dafe7:	41 89 d4             	mov    r12d,edx
  6dafea:	49 89 c5             	mov    r13,rax
  6dafed:	48 89 df             	mov    rdi,rbx
  6daff0:	e8 cb 93 c7 00       	call   13543c0 <_ZdaPv@@Base>
  6daff5:	4c 89 e8             	mov    rax,r13
  6daff8:	49 63 d4             	movsxd rdx,r12d
  6daffb:	48 89 c7             	mov    rdi,rax
  6daffe:	e8                   	.byte 0xe8
  6dafff:	25                   	.byte 0x25
