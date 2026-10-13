Disassembly of section .text:

00000000004aa6cc:
  4aa6cc:	55                   	push   rbp
  4aa6cd:	48 89 e5             	mov    rbp,rsp
  4aa6d0:	41 55                	push   r13
  4aa6d2:	41 54                	push   r12
  4aa6d4:	53                   	push   rbx
  4aa6d5:	48 83 ec 78          	sub    rsp,0x78
  4aa6d9:	48 89 7d 88          	mov    QWORD PTR [rbp-0x78],rdi
  4aa6dd:	48 89 75 80          	mov    QWORD PTR [rbp-0x80],rsi
  4aa6e1:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa6e5:	48 8b 80 90 00 00 00 	mov    rax,QWORD PTR [rax+0x90]
  4aa6ec:	48 83 f8 04          	cmp    rax,0x4
  4aa6f0:	0f 94 c0             	sete   al
  4aa6f3:	0f b6 c0             	movzx  eax,al
  4aa6f6:	89 45 90             	mov    DWORD PTR [rbp-0x70],eax
  4aa6f9:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa6fd:	48 8b 80 90 00 00 00 	mov    rax,QWORD PTR [rax+0x90]
  4aa704:	48 83 f8 02          	cmp    rax,0x2
  4aa708:	0f 94 c0             	sete   al
  4aa70b:	0f b6 c0             	movzx  eax,al
  4aa70e:	89 45 94             	mov    DWORD PTR [rbp-0x6c],eax
  4aa711:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa715:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4aa719:	48 85 c0             	test   rax,rax
  4aa71c:	74 14                	je     4aa732
  4aa71e:	83 7d 90 00          	cmp    DWORD PTR [rbp-0x70],0x0
  4aa722:	74 07                	je     4aa72b
  4aa724:	b8 05 00 00 00       	mov    eax,0x5
  4aa729:	eb 05                	jmp    4aa730
  4aa72b:	b8 03 00 00 00       	mov    eax,0x3
  4aa730:	eb 0b                	jmp    4aa73d
  4aa732:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa736:	48 8b 80 90 00 00 00 	mov    rax,QWORD PTR [rax+0x90]
  4aa73d:	89 45 98             	mov    DWORD PTR [rbp-0x68],eax
  4aa740:	c7 45 9c ff ff ff ff 	mov    DWORD PTR [rbp-0x64],0xffffffff
  4aa747:	c7 45 a0 00 00 00 00 	mov    DWORD PTR [rbp-0x60],0x0
  4aa74e:	c7 45 a4 00 00 00 00 	mov    DWORD PTR [rbp-0x5c],0x0
  4aa755:	48 c7 45 a8 00 00 00 	mov    QWORD PTR [rbp-0x58],0x0
  4aa75c:	00 
  4aa75d:	c7 45 b0 00 00 00 00 	mov    DWORD PTR [rbp-0x50],0x0
  4aa764:	c7 45 b4 00 00 00 00 	mov    DWORD PTR [rbp-0x4c],0x0
  4aa76b:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa76f:	8b 40 78             	mov    eax,DWORD PTR [rax+0x78]
  4aa772:	89 45 b8             	mov    DWORD PTR [rbp-0x48],eax
  4aa775:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa779:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  4aa77c:	89 45 bc             	mov    DWORD PTR [rbp-0x44],eax
  4aa77f:	c7 45 c0 00 00 00 00 	mov    DWORD PTR [rbp-0x40],0x0
  4aa786:	c7 45 c4 00 00 00 00 	mov    DWORD PTR [rbp-0x3c],0x0
  4aa78d:	48 c7 45 c8 00 00 00 	mov    QWORD PTR [rbp-0x38],0x0
  4aa794:	00 
  4aa795:	48 c7 45 d0 00 00 00 	mov    QWORD PTR [rbp-0x30],0x0
  4aa79c:	00 
  4aa79d:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  4aa7a4:	c7 45 dc ff ff ff ff 	mov    DWORD PTR [rbp-0x24],0xffffffff
  4aa7ab:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  4aa7b0:	0f 84 03 03 00 00    	je     4aaab9
  4aa7b6:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  4aa7ba:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aa7bd:	48 83 c0 08          	add    rax,0x8
  4aa7c1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aa7c4:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  4aa7c8:	48 89 d7             	mov    rdi,rdx
  4aa7cb:	ff d0                	call   rax
  4aa7cd:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa7d1:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  4aa7d4:	83 f8 ff             	cmp    eax,0xffffffff
  4aa7d7:	0f 84 dc 02 00 00    	je     4aaab9
  4aa7dd:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  4aa7e1:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aa7e4:	48 83 c0 20          	add    rax,0x20
  4aa7e8:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aa7eb:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  4aa7ef:	48 89 d7             	mov    rdi,rdx
  4aa7f2:	ff d0                	call   rax
  4aa7f4:	89 45 b0             	mov    DWORD PTR [rbp-0x50],eax
  4aa7f7:	81 7d b0 00 00 04 00 	cmp    DWORD PTR [rbp-0x50],0x40000
  4aa7fe:	0f 87 b5 02 00 00    	ja     4aaab9
  4aa804:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  4aa808:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aa80b:	48 83 c0 18          	add    rax,0x18
  4aa80f:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aa812:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  4aa816:	48 89 d7             	mov    rdi,rdx
  4aa819:	ff d0                	call   rax
  4aa81b:	48 89 45 a8          	mov    QWORD PTR [rbp-0x58],rax
  4aa81f:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4aa823:	0f b6 00             	movzx  eax,BYTE PTR [rax]
  4aa826:	0f b6 c0             	movzx  eax,al
  4aa829:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  4aa82c:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa830:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  4aa837:	48 85 c0             	test   rax,rax
  4aa83a:	74 62                	je     4aa89e
  4aa83c:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa840:	be 01 00 00 00       	mov    esi,0x1
  4aa845:	48 89 c7             	mov    rdi,rax
  4aa848:	e8 65 14 00 00       	call   4abcb2
  4aa84d:	85 c0                	test   eax,eax
  4aa84f:	74 09                	je     4aa85a
  4aa851:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa855:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  4aa858:	eb 07                	jmp    4aa861
  4aa85a:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa85e:	8b 40 78             	mov    eax,DWORD PTR [rax+0x78]
  4aa861:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  4aa865:	89 42 78             	mov    DWORD PTR [rdx+0x78],eax
  4aa868:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa86c:	48 8b 80 80 00 00 00 	mov    rax,QWORD PTR [rax+0x80]
  4aa873:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  4aa877:	48 83 c2 78          	add    rdx,0x78
  4aa87b:	8b 4d b0             	mov    ecx,DWORD PTR [rbp-0x50]
  4aa87e:	48 8b 5d a8          	mov    rbx,QWORD PTR [rbp-0x58]
  4aa882:	48 89 de             	mov    rsi,rbx
  4aa885:	48 89 cf             	mov    rdi,rcx
  4aa888:	ff d0                	call   rax
  4aa88a:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  4aa88d:	83 7d a0 00          	cmp    DWORD PTR [rbp-0x60],0x0
  4aa891:	0f 84 22 02 00 00    	je     4aaab9
  4aa897:	c7 45 b4 01 00 00 00 	mov    DWORD PTR [rbp-0x4c],0x1
  4aa89e:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  4aa8a1:	48 98                	cdqe
  4aa8a3:	48 f7 d8             	neg    rax
  4aa8a6:	48 01 45 a8          	add    QWORD PTR [rbp-0x58],rax
  4aa8aa:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  4aa8ad:	01 45 b0             	add    DWORD PTR [rbp-0x50],eax
  4aa8b0:	83 7d 90 00          	cmp    DWORD PTR [rbp-0x70],0x0
  4aa8b4:	74 5c                	je     4aa912
  4aa8b6:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4aa8ba:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  4aa8be:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4aa8c2:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  4aa8c5:	89 10                	mov    DWORD PTR [rax],edx
  4aa8c7:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa8cb:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4aa8cf:	48 85 c0             	test   rax,rax
  4aa8d2:	0f 84 71 01 00 00    	je     4aaa49
  4aa8d8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  4aa8dc:	c6 40 04 00          	mov    BYTE PTR [rax+0x4],0x0
  4aa8e0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa8e4:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4aa8e8:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  4aa8ec:	48 8d 4a 18          	lea    rcx,[rdx+0x18]
  4aa8f0:	48 8b 55 c8          	mov    rdx,QWORD PTR [rbp-0x38]
  4aa8f4:	48 83 c2 04          	add    rdx,0x4
  4aa8f8:	48 89 ce             	mov    rsi,rcx
  4aa8fb:	48 89 d7             	mov    rdi,rdx
  4aa8fe:	ff d0                	call   rax
  4aa900:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  4aa903:	83 7d a0 00          	cmp    DWORD PTR [rbp-0x60],0x0
  4aa907:	0f 85 ac 01 00 00    	jne    4aaab9
  4aa90d:	e9 37 01 00 00       	jmp    4aaa49
  4aa912:	83 7d 94 00          	cmp    DWORD PTR [rbp-0x6c],0x0
  4aa916:	0f 84 99 01 00 00    	je     4aaab5
  4aa91c:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  4aa920:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  4aa924:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  4aa927:	89 c2                	mov    edx,eax
  4aa929:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4aa92d:	66 89 10             	mov    WORD PTR [rax],dx
  4aa930:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa934:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4aa938:	48 85 c0             	test   rax,rax
  4aa93b:	0f 84 08 01 00 00    	je     4aaa49
  4aa941:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  4aa945:	c6 40 02 00          	mov    BYTE PTR [rax+0x2],0x0
  4aa949:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa94d:	48 8b 40 08          	mov    rax,QWORD PTR [rax+0x8]
  4aa951:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  4aa955:	48 8d 4a 18          	lea    rcx,[rdx+0x18]
  4aa959:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  4aa95d:	48 83 c2 02          	add    rdx,0x2
  4aa961:	48 89 ce             	mov    rsi,rcx
  4aa964:	48 89 d7             	mov    rdi,rdx
  4aa967:	ff d0                	call   rax
  4aa969:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  4aa96c:	83 7d a0 00          	cmp    DWORD PTR [rbp-0x60],0x0
  4aa970:	0f 85 43 01 00 00    	jne    4aaab9
  4aa976:	e9 ce 00 00 00       	jmp    4aaa49
  4aa97b:	8b 55 b0             	mov    edx,DWORD PTR [rbp-0x50]
  4aa97e:	48 8b 5d a8          	mov    rbx,QWORD PTR [rbp-0x58]
  4aa982:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa986:	8b 40 28             	mov    eax,DWORD PTR [rax+0x28]
  4aa989:	b9 00 00 00 00       	mov    ecx,0x0
  4aa98e:	48 89 de             	mov    rsi,rbx
  4aa991:	89 c7                	mov    edi,eax
  4aa993:	e8 70 09 fa ff       	call   44b308
  4aa998:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  4aa99b:	83 7d a0 00          	cmp    DWORD PTR [rbp-0x60],0x0
  4aa99f:	78 14                	js     4aa9b5
  4aa9a1:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  4aa9a4:	29 45 b0             	sub    DWORD PTR [rbp-0x50],eax
  4aa9a7:	8b 45 a0             	mov    eax,DWORD PTR [rbp-0x60]
  4aa9aa:	48 98                	cdqe
  4aa9ac:	48 01 45 a8          	add    QWORD PTR [rbp-0x58],rax
  4aa9b0:	e9 94 00 00 00       	jmp    4aaa49
  4aa9b5:	e8 89 c6 ff ff       	call   4a7043
  4aa9ba:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  4aa9bd:	83 7d a0 00          	cmp    DWORD PTR [rbp-0x60],0x0
  4aa9c1:	0f 85 81 00 00 00    	jne    4aaa48
  4aa9c7:	e8 8d c6 ff ff       	call   4a7059
  4aa9cc:	89 45 a0             	mov    DWORD PTR [rbp-0x60],eax
  4aa9cf:	83 7d a0 00          	cmp    DWORD PTR [rbp-0x60],0x0
  4aa9d3:	0f 84 df 00 00 00    	je     4aaab8
  4aa9d9:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aa9dd:	8b 80 98 00 00 00    	mov    eax,DWORD PTR [rax+0x98]
  4aa9e3:	3b 45 d8             	cmp    eax,DWORD PTR [rbp-0x28]
  4aa9e6:	7e 10                	jle    4aa9f8
  4aa9e8:	83 45 d8 01          	add    DWORD PTR [rbp-0x28],0x1
  4aa9ec:	bf 0a 00 00 00       	mov    edi,0xa
  4aa9f1:	e8 a2 78 ab 00       	call   f62298
  4aa9f6:	eb 51                	jmp    4aaa49
  4aa9f8:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  4aa9fc:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aa9ff:	48 83 c0 20          	add    rax,0x20
  4aaa03:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aaa06:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  4aaa0a:	48 89 d7             	mov    rdi,rdx
  4aaa0d:	ff d0                	call   rax
  4aaa0f:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  4aaa13:	8b 4a 28             	mov    ecx,DWORD PTR [rdx+0x28]
  4aaa16:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  4aaa19:	8b 5d d8             	mov    ebx,DWORD PTR [rbp-0x28]
  4aaa1c:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  4aaa20:	89 44 24 08          	mov    DWORD PTR [rsp+0x8],eax
  4aaa24:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  4aaa27:	89 04 24             	mov    DWORD PTR [rsp],eax
  4aaa2a:	41 89 f1             	mov    r9d,esi
  4aaa2d:	41 89 d8             	mov    r8d,ebx
  4aaa30:	48 8d 35 d9 28 eb 00 	lea    rsi,[rip+0xeb28d9]        # 135d310
  4aaa37:	bf 07 00 00 00       	mov    edi,0x7
  4aaa3c:	b8 00 00 00 00       	mov    eax,0x0
  4aaa41:	e8 56 58 ab 00       	call   f6029c
  4aaa46:	eb 71                	jmp    4aaab9
  4aaa48:	90                   	nop
  4aaa49:	83 7d b0 00          	cmp    DWORD PTR [rbp-0x50],0x0
  4aaa4d:	0f 95 c0             	setne  al
  4aaa50:	84 c0                	test   al,al
  4aaa52:	0f 85 23 ff ff ff    	jne    4aa97b
  4aaa58:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  4aaa5c:	7e 4e                	jle    4aaaac
  4aaa5e:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  4aaa62:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aaa65:	48 83 c0 20          	add    rax,0x20
  4aaa69:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aaa6c:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  4aaa70:	48 89 d7             	mov    rdi,rdx
  4aaa73:	ff d0                	call   rax
  4aaa75:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  4aaa79:	8b 4a 28             	mov    ecx,DWORD PTR [rdx+0x28]
  4aaa7c:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  4aaa7f:	8b 5d d8             	mov    ebx,DWORD PTR [rbp-0x28]
  4aaa82:	48 8b 55 88          	mov    rdx,QWORD PTR [rbp-0x78]
  4aaa86:	89 44 24 08          	mov    DWORD PTR [rsp+0x8],eax
  4aaa8a:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  4aaa8d:	89 04 24             	mov    DWORD PTR [rsp],eax
  4aaa90:	41 89 f1             	mov    r9d,esi
  4aaa93:	41 89 d8             	mov    r8d,ebx
  4aaa96:	48 8d 35 eb 28 eb 00 	lea    rsi,[rip+0xeb28eb]        # 135d388
  4aaa9d:	bf 07 00 00 00       	mov    edi,0x7
  4aaaa2:	b8 00 00 00 00       	mov    eax,0x0
  4aaaa7:	e8 f0 57 ab 00       	call   f6029c
  4aaaac:	c7 45 9c 01 00 00 00 	mov    DWORD PTR [rbp-0x64],0x1
  4aaab3:	eb 04                	jmp    4aaab9
  4aaab5:	90                   	nop
  4aaab6:	eb 01                	jmp    4aaab9
  4aaab8:	90                   	nop
  4aaab9:	83 7d 9c 01          	cmp    DWORD PTR [rbp-0x64],0x1
  4aaabd:	0f 84 8c 00 00 00    	je     4aab4f
  4aaac3:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  4aaac8:	74 7b                	je     4aab45
  4aaaca:	83 7d b4 00          	cmp    DWORD PTR [rbp-0x4c],0x0
  4aaace:	74 75                	je     4aab45
  4aaad0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aaad4:	48 8b 80 88 00 00 00 	mov    rax,QWORD PTR [rax+0x88]
  4aaadb:	48 85 c0             	test   rax,rax
  4aaade:	74 5b                	je     4aab3b
  4aaae0:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aaae4:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  4aaae7:	89 50 78             	mov    DWORD PTR [rax+0x78],edx
  4aaaea:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aaaee:	48 8b 98 88 00 00 00 	mov    rbx,QWORD PTR [rax+0x88]
  4aaaf5:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aaaf9:	4c 8d 68 78          	lea    r13,[rax+0x78]
  4aaafd:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  4aab01:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aab04:	48 83 c0 18          	add    rax,0x18
  4aab08:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aab0b:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  4aab0f:	48 89 d7             	mov    rdi,rdx
  4aab12:	ff d0                	call   rax
  4aab14:	49 89 c4             	mov    r12,rax
  4aab17:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  4aab1b:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aab1e:	48 83 c0 20          	add    rax,0x20
  4aab22:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aab25:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  4aab29:	48 89 d7             	mov    rdi,rdx
  4aab2c:	ff d0                	call   rax
  4aab2e:	89 c0                	mov    eax,eax
  4aab30:	4c 89 ea             	mov    rdx,r13
  4aab33:	4c 89 e6             	mov    rsi,r12
  4aab36:	48 89 c7             	mov    rdi,rax
  4aab39:	ff d3                	call   rbx
  4aab3b:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aab3f:	8b 55 b8             	mov    edx,DWORD PTR [rbp-0x48]
  4aab42:	89 50 78             	mov    DWORD PTR [rax+0x78],edx
  4aab45:	48 8b 45 88          	mov    rax,QWORD PTR [rbp-0x78]
  4aab49:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  4aab4c:	89 50 18             	mov    DWORD PTR [rax+0x18],edx
  4aab4f:	48 83 7d 80 00       	cmp    QWORD PTR [rbp-0x80],0x0
  4aab54:	74 1f                	je     4aab75
  4aab56:	48 8b 45 80          	mov    rax,QWORD PTR [rbp-0x80]
  4aab5a:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aab5d:	48 83 c0 10          	add    rax,0x10
  4aab61:	48 8b 00             	mov    rax,QWORD PTR [rax]
  4aab64:	48 8b 55 80          	mov    rdx,QWORD PTR [rbp-0x80]
  4aab68:	48 89 d7             	mov    rdi,rdx
  4aab6b:	ff d0                	call   rax
  4aab6d:	48 c7 45 80 00 00 00 	mov    QWORD PTR [rbp-0x80],0x0
  4aab74:	00 
  4aab75:	8b 45 9c             	mov    eax,DWORD PTR [rbp-0x64]
  4aab78:	48 83 c4 78          	add    rsp,0x78
  4aab7c:	5b                   	pop    rbx
  4aab7d:	41 5c                	pop    r12
  4aab7f:	41 5d                	pop    r13
  4aab81:	c9                   	leave
  4aab82:	c3                   	ret
