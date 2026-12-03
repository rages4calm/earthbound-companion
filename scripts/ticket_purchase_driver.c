/* Complete compiled purchase branches; no owner saves or walking simulation. */
#include "game/display_text.c"
#include "game/inventory.h"
#include "entity/entity.h"
#include "platform/pc_options.h"
#include <stdio.h>
extern int eb_platform_main(int,char**);
#define CHECK(x) do{if(!(x)){fprintf(stderr,"FAIL %d: %s\n",__LINE__,#x);return 10;}}while(0)
static int run(const uint8_t *entry,size_t size){
 ModeState init={0};dt_setup_init(&init,entry,size);memset(&g_mode_stack,0,sizeof(g_mode_stack));mode_push(GAME_MODE_DISPLAY_TEXT,&init);
 for(unsigned tick=0;tick<10000&&g_mode_stack.depth;tick++){
  unsigned d=g_mode_stack.depth-1,mode=g_mode_stack.mode[d];
  if(mode==GAME_MODE_TEXT_PROMPT||mode==GAME_MODE_TEXT_DELAY){mode_pop(0);continue;}
  set_instant_printing();StepResult r=mode_dispatch_step(mode,&g_mode_stack.state[d]);if(r.kind==STEP_PUSH)mode_push(r.push_mode,r.push_init);else if(r.kind==STEP_POP)mode_pop(r.pop_result);
 }
 return !g_mode_stack.depth;
}
int main(int argc,char**argv){
 char*boot[]={"fixture","--assets",argv[1],"--session-dir",argv[2],"--allow-redux-development","--headless","--frames","1","--inspect-shuffle"};CHECK(!eb_platform_main(10,boot));
 CHECK(maternalbound_enabled());text_system_init();display_text_init();window_system_init();pc_options.instant_text=1;
 /* Private RAM copy only: omit the two doorman movement subroutines because
  * this dialogue fixture has no map/event banks. Ownership checks, ticket
  * removal and the theater entry flag still execute from compiled dialogue. */
 uint8_t *fixture_blob=malloc(dialogue_blob_size);CHECK(fixture_blob);
 memcpy(fixture_blob,dialogue_blob,dialogue_blob_size);dialogue_blob=fixture_blob;
 const uint32_t movement[]={0xC8897F,0xC88988};
 for(unsigned i=0;i<2;i++){const uint8_t *p=resolve_text_addr(movement[i],NULL);CHECK(p);fixture_blob[p-dialogue_blob]=0x02;}
 unsigned failures=0;const uint32_t vendors[]={0xC82945,0xC6DA6D};
 for(unsigned vendor=0;vendor<2;vendor++)for(int keys=0;keys<2;keys++)for(int recipient=1;recipient<=3;recipient++){
  game_state.party_count=game_state.player_controlled_party_count=3;party_ever_joined_mask=7;
  memset(key_items_pool,0,sizeof(key_items_pool));memset(event_flags,0,sizeof(event_flags));
  for(int p=0;p<3;p++){game_state.party_members[p]=game_state.party_order[p]=p+1;memset(party_characters[p].items,0,ITEM_INVENTORY_SIZE);}
  for(int p=0;p<recipient-1;p++)memset(party_characters[p].items,42,ITEM_INVENTORY_SIZE);
  if(keys)event_flag_set(781);game_state.money_carried=100;
  close_all_windows();create_window(WINDOW_TEXT_STANDARD);set_working_memory(0);set_argument_memory(0);
  TextBlock *block=NULL;const uint8_t *entry=resolve_text_addr(vendors[vendor],&block);CHECK(entry&&block);
  CHECK(run(entry,block->size-(size_t)(entry-block->data)));
  printf("PURCHASE vendor=%u keys=%d recipient=%d cash=%u goods=%u pool=%u menu_flag=%d\n",vendor,keys,recipient,(unsigned)game_state.money_carried,party_characters[recipient-1].items[0],key_items_find(178),event_flag_get(788));
  if(game_state.money_carried!=70 || (keys?!event_flag_get(788):party_characters[recipient-1].items[0]!=178))failures++;
  /* Face the real doorman from below. Movement itself is not animated. */
  entity_system_init();entities.first_entity=1;entities.next_entity[1]=-1;
  entities.npc_ids[1]=849;entities.script_table[1]=-1;entities.abs_x[0]=entities.abs_x[1]=100;
  entities.abs_y[0]=120;entities.abs_y[1]=100;game_state.current_party_members=0;
  close_all_windows();create_window(WINDOW_TEXT_STANDARD);set_working_memory(recipient);set_argument_memory(1);
  entry=resolve_text_addr(keys?0xC6DB0A:0xC6DBD5,&block);CHECK(entry&&block);
  CHECK(run(entry,block->size-(size_t)(entry-block->data)));
  printf("DOORMAN keys=%d entry_flag=%d goods=%u\n",keys,event_flag_get(789),party_characters[recipient-1].items[0]);
  CHECK(event_flag_get(789));CHECK(keys || !party_characters[recipient-1].items[0]);
 }
 CHECK(!failures);
 for(int keys=0;keys<2;keys++){
  memset(key_items_pool,0,sizeof(key_items_pool));
  if(keys)event_flag_set(781);else event_flag_clear(781);
  for(int p=0;p<3;p++)memset(party_characters[p].items,42,ITEM_INVENTORY_SIZE);
  key_items_give(178);CHECK(restore_redux_regular_key_pool_items()==0);CHECK(key_items_find(178)==178);
  party_characters[2].items[13]=0;CHECK(restore_redux_regular_key_pool_items()==1);
  CHECK(party_characters[2].items[13]==178);CHECK(!key_items_find(178));CHECK(!restore_redux_regular_key_pool_items());
 }
 puts("PASS full compiled purchases and doorman acceptance, both vendors/Keys settings/three recipients; hidden-ticket recovery retains full-bag overflow and is idempotent. NPC movement subroutines stubbed in private RAM.");return 0;
}
